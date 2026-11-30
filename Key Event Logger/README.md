# Key Event Logger

Uygulamanın odaklanmış test alanındaki tuş olaylarının zamanını, türünü ve fiziksel tuş kodunu gösterir.

## Teknolojiler

ASP.NET Core, C#, DOM Keyboard Events.

## Çalıştırma

.NET 8 SDK kurulu olmalıdır.

```sh
dotnet run --urls http://localhost:5112
```

Tarayıcıda http://localhost:5112 adresini açın.

Kaydı başlatıp test alanında tuşlara basın. Olaylar yalnızca bu alan odaktayken yakalanır. Duraklat ve Temizle düğmeleriyle tabloyu yönetin.

## Ekran görüntüleri

![Başlangıç görünümü](docs/baslangic.png)

![Uygulama görünümü](docs/kullanim.png)
