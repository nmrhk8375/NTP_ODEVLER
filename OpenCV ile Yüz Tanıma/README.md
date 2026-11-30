# OpenCV ile Yüz Tanıma

Kayıt fotoğraflarındaki yüzleri OpenCV ile algılar ve sorgu fotoğrafını kayıtlı kişilerle karşılaştırır.

## Teknolojiler

ASP.NET Core, C#, OpenCvSharp, Haar Cascade, LBPH.

## Çalıştırma

.NET 8 SDK kurulu olmalıdır.

```sh
dotnet run --urls http://localhost:5115
```

Tarayıcıda http://localhost:5115 adresini açın.

Windows x64 veya Linux x64 kullanın. Windows için Visual C++ 2022 Redistributable, Linux için GTK3 çalışma zamanı (Ubuntu/Debian üzerinde libgtk-3-0 veya dağıtımın eşdeğer paketi) kurulmalıdır. Haar Cascade modeli depo ile birlikte gelir. İzinli ve tek yüz içeren JPEG veya PNG dosyaları kullanın. Bir kişi için farklı açılardan birkaç örnek kaydedin ve başka bir fotoğrafla karşılaştırın. Örnekler sunucu belleğinde tutulur ve yeniden başlatınca silinir. Eşik bir ders demosu için sabittir.

## Ekran görüntüleri

![Başlangıç görünümü](docs/baslangic.png)

![Uygulama görünümü](docs/kullanim.png)

## Kaynaklar

- [OpenCV 4.13 Haar Cascade modeli](https://github.com/opencv/opencv/blob/4.13.0/data/haarcascades/haarcascade_frontalface_default.xml). Modelin lisans metni XML dosyasının başındadır.
- [Ekran görüntüsündeki örnek fotoğraf](https://scikit-image.org/docs/0.24.x/api/skimage.data.html#skimage.data.astronaut). Fotoğraf NASA’ya aittir ve Eileen Collins’i gösterir.
