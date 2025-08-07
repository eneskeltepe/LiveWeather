using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LiveWeather.Services;
using LiveWeather.Models;

namespace LiveWeather.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        private readonly IWeatherService _weatherService;

        [BindProperty]
        public string SearchCity { get; set; } = string.Empty; // Ýlk açýlýþta boþ

        public WeatherResponse? WeatherData { get; set; }
        public string? ErrorMessage { get; set; }

        public IndexModel(ILogger<IndexModel> logger, IWeatherService weatherService)
        {
            _logger = logger;
            _weatherService = weatherService;
        }

        public async Task OnGetAsync()
        {
            // TempData'dan verileri al
            if (TempData.TryGetValue("ErrorMessage", out var errorMsg))
            {
                ErrorMessage = errorMsg?.ToString();
            }

            if (TempData.TryGetValue("WeatherData", out var weatherJson))
            {
                try
                {
                    WeatherData = System.Text.Json.JsonSerializer.Deserialize<WeatherResponse>(weatherJson?.ToString() ?? "");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "TempData'dan weather data deserialize edilemedi");
                }
            }

            // Ýlk açýlýþta otomatik veri yükleme yapmýyoruz - JavaScript handle ediyor
            _logger.LogInformation("Index page loaded - JavaScript will handle auto location detection");
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrWhiteSpace(SearchCity))
            {
                ErrorMessage = "Lütfen bir þehir adý girin.";
                return Page();
            }

            await LoadWeatherData(SearchCity);
            return Page();
        }

        public async Task<IActionResult> OnPostLocationWeatherAsync(double latitude, double longitude)
        {
            try
            {
                _logger.LogInformation($"Received coordinates: Latitude={latitude}, Longitude={longitude}");
                
                // ?? Koordinat düzeltme mantýðý ekle
                double correctedLat = latitude;
                double correctedLon = longitude;
                
                // Eðer koordinatlar çok büyükse (ondalýk nokta eksikse), düzelt
                if (Math.Abs(latitude) > 90)
                {
                    // Örnek: 41054612 -> 41.054612
                    var latStr = latitude.ToString();
                    if (latStr.Length > 2)
                    {
                        var integerPart = latStr.Substring(0, 2);
                        var decimalPart = latStr.Substring(2);
                        if (double.TryParse($"{integerPart}.{decimalPart}", System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var parsed))
                        {
                            correctedLat = parsed;
                        }
                    }
                }
                
                if (Math.Abs(longitude) > 180)
                {
                    // Örnek: 28955873 -> 28.955873
                    var lonStr = longitude.ToString();
                    if (lonStr.Length > 2)
                    {
                        var integerPart = lonStr.Substring(0, 2);
                        var decimalPart = lonStr.Substring(2);
                        if (double.TryParse($"{integerPart}.{decimalPart}", System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var parsed))
                        {
                            correctedLon = parsed;
                        }
                    }
                }
                
                _logger.LogInformation($"Corrected coordinates: Latitude={correctedLat}, Longitude={correctedLon}");
                
                var weatherData = await _weatherService.GetWeatherByCoordinatesAsync(correctedLat, correctedLon);
                
                if (weatherData == null)
                {
                    TempData["ErrorMessage"] = "Konumunuz için hava durumu bilgisi bulunamadý. Lütfen tekrar deneyin.";
                    _logger.LogWarning($"No weather data found for coordinates: {correctedLat}, {correctedLon}");
                }
                else
                {
                    // Baþarýlý durumda TempData'ya kaydet
                    TempData["WeatherData"] = System.Text.Json.JsonSerializer.Serialize(weatherData);
                    _logger.LogInformation($"Weather data found for location: {weatherData.Current?.Location}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Konum tabanlý hava durumu verileri alýnýrken hata oluþtu");
                TempData["ErrorMessage"] = "Konum tabanlý hava durumu verileri alýnýrken bir hata oluþtu.";
            }

            // Clean URL redirect - handler'ý URL'den temizle
            return RedirectToPage("/Index");
        }

        private async Task LoadWeatherData(string city)
        {
            try
            {
                _logger.LogInformation($"Loading weather data for city: {city}");
                
                WeatherData = await _weatherService.GetWeatherAsync(city);
                
                if (WeatherData == null)
                {
                    ErrorMessage = $"'{city}' þehri için hava durumu bilgisi bulunamadý. Lütfen þehir adýný kontrol edin.";
                    _logger.LogWarning($"No weather data found for city: {city}");
                }
                else
                {
                    ErrorMessage = null;
                    _logger.LogInformation($"Weather data loaded successfully for city: {city}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Hava durumu verileri alýnýrken hata oluþtu");
                ErrorMessage = "Hava durumu verileri alýnýrken bir hata oluþtu. Lütfen daha sonra tekrar deneyin.";
            }
        }
    }
}
