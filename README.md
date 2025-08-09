# LiveWeather - Canlı Hava Durumu

🌐 **[Canlı Demo - LiveWeather Uygulamasını Deneyin](https://liveweather-fybdg0fzdzcphvdd.italynorth-01.azurewebsites.net/)**

LiveWeather, ASP.NET Core ile geliştirilmiş bir hava durumu uygulamasıdır. OpenWeatherMap API'sini kullanarak gerçek zamanlı hava durumu bilgileri, UV indeksi ve hava kalitesi verilerini sunar.

## Özellikler

- 🌤️ Gerçek zamanlı hava durumu bilgileri
- 📍 Şehir adı ile arama
- 🎯 GPS konumu ile otomatik konum tespiti
- 🌞 UV indeksi gösterimi
- 🌬️ Hava kalitesi bilgileri
- 📱 Responsive tasarım

## Ekran Görüntüsü

![LiveWeather Ana Sayfa](/LiveWeather/public/screenshots/HomePage.png)

## Kurulum

### Gereksinimler

- .NET 9.0 SDK
- OpenWeatherMap API anahtarı

### Kurulum Adımları

1. **Projeyi klonlayın:**
   ```bash
   git clone https://github.com/[eneskeltepe]/LiveWeather.git
   cd LiveWeather
   ```

2. **API anahtarını yapılandırın:**
   - `appsettings.example.json` dosyasını `appsettings.json` olarak kopyalayın
   - [OpenWeatherMap](https://openweathermap.org/api) sitesinden ücretsiz API anahtarı alın
   - `appsettings.json` dosyasında `YOUR_OPENWEATHERMAP_API_KEY_HERE` kısmını gerçek API anahtarınızla değiştirin

3. **Bağımlılıkları yükleyin ve çalıştırın:**
   ```bash
   cd LiveWeather
   dotnet restore
   dotnet run
   ```

4. **Tarayıcıda açın:**
   - Uygulama `https://localhost:5001` adresinde çalışacaktır

## Teknolojiler

- ASP.NET Core 9.0
- Razor Pages
- Bootstrap 5
- OpenWeatherMap API
- HttpClient

## Lisans

Bu proje MIT lisansı altında lisanslanmıştır.
