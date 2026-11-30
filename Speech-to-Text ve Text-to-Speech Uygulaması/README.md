# Speech-to-Text ve Text-to-Speech Uygulaması

Mikrofonla konuşmayı metne çevirir ve yazılan metni seslendirir.

## Teknolojiler

ASP.NET Core, C#, Web Speech API.

## Çalıştırma

.NET 8 SDK kurulu olmalıdır.

```sh
dotnet run --urls http://localhost:5114
```

Tarayıcıda http://localhost:5114 adresini açın.

Konuşma tanıma için Web Speech API destekli bir tarayıcı (ör. Chrome), mikrofon izni ve tarayıcının kullandığı tanıma hizmetine erişim gerekir. Dil seçin ve Dinle düğmesine basın. Metni Seslendir düğmesiyle okuyun. Sesler işletim sistemi ve tarayıcıya bağlıdır.

## Ekran görüntüleri

![Başlangıç görünümü](docs/baslangic.png)

![Uygulama görünümü](docs/kullanim.png)
