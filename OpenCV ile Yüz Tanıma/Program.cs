using Microsoft.AspNetCore.Http.Features;
using OpenCvSharp;
using OpenCvSharp.Face;

const int PhotoLimit = 4 * 1024 * 1024;
Environment.SetEnvironmentVariable("OPENCV_IO_MAX_IMAGE_PIXELS", "12000000");
var builder = WebApplication.CreateBuilder(args);
builder.WebHost.ConfigureKestrel(options => options.Limits.MaxRequestBodySize = PhotoLimit + 16384);
builder.Services.Configure<FormOptions>(options => options.MultipartBodyLengthLimit = PhotoLimit);
builder.Services.AddSingleton<FaceCatalog>();
var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapPost("/enroll", (HttpRequest request, FaceCatalog catalog) => Process(request, catalog, true));
app.MapPost("/predict", (HttpRequest request, FaceCatalog catalog) => Process(request, catalog, false));
app.Run();

static async Task<IResult> Process(HttpRequest request, FaceCatalog catalog, bool enroll)
{
    if (!request.HasFormContentType) return Results.BadRequest(new { message = "Bir fotoğraf seçin." });
    try
    {
        var form = await request.ReadFormAsync(request.HttpContext.RequestAborted);
        var photo = form.Files.GetFile("photo");
        if (photo is null || photo.Length is 0 or > PhotoLimit)
            return Results.BadRequest(new { message = "Fotoğraf en fazla 4 MB olabilir." });
        var name = form["name"].ToString().Trim();
        if (enroll && name.Length is < 1 or > 40)
            return Results.BadRequest(new { message = "1–40 karakterlik bir ad girin." });

        using var stream = new MemoryStream();
        await photo.CopyToAsync(stream, request.HttpContext.RequestAborted);
        var bytes = stream.ToArray();
        var jpeg = bytes.Length > 3 && bytes[0] == 255 && bytes[1] == 216 && bytes[2] == 255;
        var png = bytes.AsSpan().StartsWith(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 });
        if (!jpeg && !png) return Results.BadRequest(new { message = "JPEG veya PNG seçin." });
        using var face = catalog.Extract(bytes);
        var result = enroll ? catalog.Enroll(name, face) : catalog.Identify(face);
        return Results.Ok(new { message = result });
    }
    catch (InvalidDataException)
    {
        return Results.BadRequest(new { message = "Fotoğraf yüklenemedi." });
    }
    catch (InvalidOperationException error)
    {
        return Results.BadRequest(new { message = error.Message });
    }
    catch (OpenCVException error)
    {
        appLog(request, error);
        return Results.BadRequest(new { message = "Fotoğraf OpenCV ile işlenemedi." });
    }
    catch (Exception error) when (error is DllNotFoundException or TypeInitializationException)
    {
        appLog(request, error);
        return Results.Json(new { message = "OpenCV çalışma zamanı yüklenemedi. README kurulum adımlarını kontrol edin." }, statusCode: 503);
    }

    static void appLog(HttpRequest request, Exception error) =>
        request.HttpContext.RequestServices.GetRequiredService<ILogger<FaceCatalog>>()
            .LogWarning(error, "OpenCV isteği işlenemedi.");
}

sealed class FaceCatalog(IWebHostEnvironment environment) : IDisposable
{
    private const int ImageSize = 128;
    private const double Threshold = 65;
    private readonly object sync = new();
    private readonly List<Sample> samples = [];
    private readonly List<string> names = [];
    private LBPHFaceRecognizer? model;

    public Mat Extract(byte[] bytes)
    {
        var path = Path.Combine(environment.ContentRootPath, "haarcascade_frontalface_default.xml");
        if (!File.Exists(path)) throw new InvalidOperationException("Haar Cascade XML dosyası proje kökünde bulunamadı.");

        using var image = Cv2.ImDecode(bytes, ImreadModes.Grayscale);
        if (image.Empty()) throw new InvalidOperationException("Fotoğraf okunamadı.");
        using var detector = new CascadeClassifier(path);
        var faces = detector.DetectMultiScale(image, 1.15, 5, minSize: new Size(40, 40));
        if (faces.Length != 1) throw new InvalidOperationException("Fotoğrafta tam bir yüz bulunmalıdır.");

        using var region = new Mat(image, faces[0]);
        using var resized = new Mat();
        Cv2.Resize(region, resized, new Size(ImageSize, ImageSize));
        var normalized = new Mat();
        try
        {
            Cv2.EqualizeHist(resized, normalized);
            return normalized;
        }
        catch
        {
            normalized.Dispose();
            throw;
        }
    }

    public string Enroll(string name, Mat face)
    {
        lock (sync)
        {
            if (samples.Count >= 100) throw new InvalidOperationException("Örnek sınırına ulaşıldı.");
            var label = names.FindIndex(existing => StringComparer.OrdinalIgnoreCase.Equals(existing, name));
            var isNew = label < 0;
            if (isNew) label = names.Count;

            using var candidate = face.Clone();
            var next = LBPHFaceRecognizer.Create(threshold: Threshold);
            try
            {
                next.Train(samples.Select(sample => sample.Image).Append(candidate),
                    samples.Select(sample => sample.Label).Append(label));
                samples.Add(new Sample(candidate.Clone(), label));
                if (isNew) names.Add(name);
            }
            catch
            {
                next.Dispose();
                throw;
            }

            model?.Dispose();
            model = next;
            return $"Örnek kaydedildi: {names[label]}. Toplam örnek: {samples.Count}.";
        }
    }

    public string Identify(Mat face)
    {
        lock (sync)
        {
            if (model is null) throw new InvalidOperationException("Önce en az bir örnek kaydedin.");
            model.Predict(face, out var label, out var distance);
            return label < 0 ? "Bilinmeyen yüz." : $"En yakın eşleşme: {names[label]} · LBPH uzaklığı: {distance:F1}";
        }
    }

    public void Dispose()
    {
        model?.Dispose();
        foreach (var sample in samples) sample.Image.Dispose();
    }

    private record Sample(Mat Image, int Label);
}
