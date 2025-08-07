using LiveWeather.Models;
using System.Text.Json;
using System.Globalization;

namespace LiveWeather.Services
{
    public interface IWeatherService
    {
        Task<WeatherResponse?> GetWeatherAsync(string city);
        Task<WeatherResponse?> GetWeatherByCoordinatesAsync(double latitude, double longitude);
        Task<UVData?> GetUVIndexAsync(double latitude, double longitude); // ? YEN�
        Task<AirQualityData?> GetAirQualityAsync(double latitude, double longitude); // ? YEN�
    }

    public class WeatherService : IWeatherService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<WeatherService> _logger;
        private readonly string _apiKey;
        private readonly string _baseUrl = "https://api.openweathermap.org/data/2.5";

        public WeatherService(HttpClient httpClient, IConfiguration configuration, ILogger<WeatherService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
            
            // �nce yap�land�rmadan almaya �al��, yoksa sabit de�eri kullan
            _apiKey = _configuration["OpenWeatherMap:ApiKey"] ?? "7bcec6132d842e140b21b1ebee3d7f8e";
            
            if (string.IsNullOrEmpty(_apiKey))
            {
                _logger.LogWarning("OpenWeatherMap API key is not configured. Please add 'OpenWeatherMap:ApiKey' to your configuration.");
            }
        }

        public async Task<WeatherResponse?> GetWeatherAsync(string city)
        {
            try
            {
                if (string.IsNullOrEmpty(_apiKey))
                {
                    _logger.LogError("OpenWeatherMap API key is not configured");
                    return null;
                }

                // Mevcut hava durumu
                var currentUrl = $"{_baseUrl}/weather?q={Uri.EscapeDataString(city)}&appid={_apiKey}&units=metric&lang=tr";
                
                _logger.LogInformation($"Making city request to: {currentUrl.Replace(_apiKey, "***")}");
                
                var currentResponse = await _httpClient.GetAsync(currentUrl);
                
                if (!currentResponse.IsSuccessStatusCode)
                {
                    var errorContent = await currentResponse.Content.ReadAsStringAsync();
                    _logger.LogError($"OpenWeatherMap current weather request failed: {currentResponse.StatusCode} - {currentResponse.ReasonPhrase}. Content: {errorContent}");
                    return null;
                }

                var currentJson = await currentResponse.Content.ReadAsStringAsync();
                _logger.LogDebug($"Received city JSON: {currentJson}");
                
                var currentWeather = JsonSerializer.Deserialize<OpenWeatherMapResponse>(currentJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                // 5 g�nl�k tahmin
                var forecastUrl = $"{_baseUrl}/forecast?q={Uri.EscapeDataString(city)}&appid={_apiKey}&units=metric&lang=tr";
                var forecastResponse = await _httpClient.GetAsync(forecastUrl);
                
                ForecastResponse? forecast = null;
                if (forecastResponse.IsSuccessStatusCode)
                {
                    var forecastJson = await forecastResponse.Content.ReadAsStringAsync();
                    forecast = JsonSerializer.Deserialize<ForecastResponse>(forecastJson, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                }

                return MapToWeatherResponse(currentWeather, forecast);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error fetching weather data for city: {city}");
                return null;
            }
        }

        public async Task<WeatherResponse?> GetWeatherByCoordinatesAsync(double latitude, double longitude)
        {
            try
            {
                if (string.IsNullOrEmpty(_apiKey))
                {
                    _logger.LogError("OpenWeatherMap API key is not configured");
                    return null;
                }

                // Koordinat ge�erlili�ini kontrol et
                if (double.IsNaN(latitude) || double.IsNaN(longitude) || 
                    latitude < -90 || latitude > 90 || longitude < -180 || longitude > 180)
                {
                    _logger.LogError($"Invalid coordinates received: Latitude={latitude}, Longitude={longitude}");
                    return null;
                }

                // Koordinatlar� InvariantCulture ile formatla
                var lat = latitude.ToString("F6", CultureInfo.InvariantCulture);
                var lon = longitude.ToString("F6", CultureInfo.InvariantCulture);

                // Mevcut hava durumu
                var currentUrl = $"{_baseUrl}/weather?lat={lat}&lon={lon}&appid={_apiKey}&units=metric&lang=tr";
                
                _logger.LogInformation($"?? Making coordinate request to: {currentUrl.Replace(_apiKey, "***")}");
                _logger.LogInformation($"?? Original coordinates: Latitude={latitude}, Longitude={longitude}");
                _logger.LogInformation($"?? Formatted coordinates: lat={lat}, lon={lon}");
                
                var currentResponse = await _httpClient.GetAsync(currentUrl);
                
                if (!currentResponse.IsSuccessStatusCode)
                {
                    var errorContent = await currentResponse.Content.ReadAsStringAsync();
                    _logger.LogError($"? OpenWeatherMap coordinate weather request failed: {currentResponse.StatusCode} - {currentResponse.ReasonPhrase}");
                    _logger.LogError($"? Error content: {errorContent}");
                    
                    // API hata kodlar�n� daha detayl� logla
                    if (currentResponse.StatusCode == System.Net.HttpStatusCode.NotFound)
                    {
                        _logger.LogWarning($"??? Location not found for coordinates: {lat}, {lon}");
                    }
                    else if (currentResponse.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    {
                        _logger.LogError($"?? API Key unauthorized. Check your OpenWeatherMap API key.");
                    }
                    
                    return null;
                }

                var currentJson = await currentResponse.Content.ReadAsStringAsync();
                _logger.LogDebug($"?? Received coordinate JSON: {currentJson}");
                
                var currentWeather = JsonSerializer.Deserialize<OpenWeatherMapResponse>(currentJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (currentWeather?.Name == null)
                {
                    _logger.LogWarning($"?? No location name found in API response for coordinates: {lat}, {lon}");
                }
                else
                {
                    _logger.LogInformation($"? Found location: {currentWeather.Name} for coordinates: {lat}, {lon}");
                }

                // 5 g�nl�k tahmin
                var forecastUrl = $"{_baseUrl}/forecast?lat={lat}&lon={lon}&appid={_apiKey}&units=metric&lang=tr";
                var forecastResponse = await _httpClient.GetAsync(forecastUrl);
                
                ForecastResponse? forecast = null;
                if (forecastResponse.IsSuccessStatusCode)
                {
                    var forecastJson = await forecastResponse.Content.ReadAsStringAsync();
                    forecast = JsonSerializer.Deserialize<ForecastResponse>(forecastJson, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    _logger.LogInformation($"? Forecast data retrieved successfully");
                }
                else
                {
                    _logger.LogWarning($"?? Forecast request failed: {forecastResponse.StatusCode}");
                }

                var result = MapToWeatherResponse(currentWeather, forecast);
                
                // ? YEN�: UV Index ve Hava Kalitesi verilerini paralel olarak al
                if (result != null)
                {
                    var uvTask = GetUVIndexAsync(latitude, longitude);
                    var airQualityTask = GetAirQualityAsync(latitude, longitude);
                    
                    await Task.WhenAll(uvTask, airQualityTask);
                    
                    result.UVIndex = await uvTask;
                    result.AirQuality = await airQualityTask;
                }
                
                if (result?.Current != null)
                {
                    _logger.LogInformation($"?? Successfully mapped weather data for coordinates ({lat}, {lon}) - Location: {result.Current.Location}, Country: {result.Current.Country}");
                    _logger.LogInformation($"??? Temperature: {result.Current.Temperature}�C, Condition: {result.Current.Condition}");
                }
                else
                {
                    _logger.LogError($"? Failed to map weather response for coordinates: {lat}, {lon}");
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"?? Exception occurred while fetching weather data for coordinates: {latitude}, {longitude}");
                return null;
            }
        }

        // ? YEN�: UV Index API
        public async Task<UVData?> GetUVIndexAsync(double latitude, double longitude)
        {
            try
            {
                var lat = latitude.ToString("F6", CultureInfo.InvariantCulture);
                var lon = longitude.ToString("F6", CultureInfo.InvariantCulture);
                
                var uvUrl = $"{_baseUrl}/uvi?lat={lat}&lon={lon}&appid={_apiKey}";
                
                _logger.LogInformation($"?? Making UV request to: {uvUrl.Replace(_apiKey, "***")}");
                
                var uvResponse = await _httpClient.GetAsync(uvUrl);
                
                if (!uvResponse.IsSuccessStatusCode)
                {
                    _logger.LogWarning($"?? UV Index request failed: {uvResponse.StatusCode}");
                    return null;
                }

                var uvJson = await uvResponse.Content.ReadAsStringAsync();
                var uvData = JsonSerializer.Deserialize<UVResponse>(uvJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (uvData != null)
                {
                    return MapUVData(uvData.Value);
                }
                
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching UV index data");
                return null;
            }
        }

        // ? YEN�: Hava Kalitesi API
        public async Task<AirQualityData?> GetAirQualityAsync(double latitude, double longitude)
        {
            try
            {
                var lat = latitude.ToString("F6", CultureInfo.InvariantCulture);
                var lon = longitude.ToString("F6", CultureInfo.InvariantCulture);
                
                var airUrl = $"{_baseUrl}/air_pollution?lat={lat}&lon={lon}&appid={_apiKey}";
                
                _logger.LogInformation($"?? Making Air Quality request to: {airUrl.Replace(_apiKey, "***")}");
                
                var airResponse = await _httpClient.GetAsync(airUrl);
                
                if (!airResponse.IsSuccessStatusCode)
                {
                    _logger.LogWarning($"?? Air Quality request failed: {airResponse.StatusCode}");
                    return null;
                }

                var airJson = await airResponse.Content.ReadAsStringAsync();
                var airData = JsonSerializer.Deserialize<AirQualityResponse>(airJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (airData?.List?.FirstOrDefault() != null)
                {
                    return MapAirQualityData(airData.List.First());
                }
                
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching air quality data");
                return null;
            }
        }

        private static WeatherResponse? MapToWeatherResponse(OpenWeatherMapResponse? current, ForecastResponse? forecast)
        {
            if (current?.Main == null || current.Weather == null || !current.Weather.Any())
                return null;

            var response = new WeatherResponse
            {
                Current = new WeatherData
                {
                    Location = current.Name,
                    Country = current.Sys?.Country,
                    Temperature = Math.Round(current.Main.Temp, 1),
                    Condition = current.Weather.First().Description,
                    Icon = $"https://openweathermap.org/img/wn/{current.Weather.First().Icon}@2x.png",
                    FeelsLike = Math.Round(current.Main.Feels_like, 1),
                    Humidity = current.Main.Humidity,
                    WindSpeed = Math.Round(current.Wind?.Speed ?? 0, 1),
                    WindDirection = GetWindDirection(current.Wind?.Deg ?? 0),
                    Pressure = current.Main.Pressure,
                    UV = 0, // Bu ayr� API'den gelecek
                    Visibility = Math.Round(current.Visibility / 1000, 1), // Convert to km
                    LastUpdated = DateTimeOffset.FromUnixTimeSeconds(current.Dt).DateTime
                },
                Forecast = new List<WeatherForecast>(),
                HourlyForecast = new List<HourlyWeather>() // ? YEN�
            };

            // Tahmin verilerini i�le (g�nl�k max/min s�cakl�k hesaplama)
            if (forecast?.List != null)
            {
                // ? YEN�: Saatlik tahmin verileri (ilk 24 saat)
                var hourlyForecasts = forecast.List
                    .Where(item => item.Weather != null && item.Weather.Any() && item.Main != null)
                    .Take(8) // 8 x 3 saat = 24 saat
                    .Select(item => new HourlyWeather
                    {
                        DateTime = DateTimeOffset.FromUnixTimeSeconds(item.Dt).DateTime,
                        Temperature = Math.Round(item.Main?.Temp ?? 0, 1),
                        FeelsLike = Math.Round(item.Main?.Feels_like ?? 0, 1),
                        Humidity = item.Main?.Humidity ?? 0,
                        WindSpeed = Math.Round(item.Wind?.Speed ?? 0, 1),
                        ChanceOfRain = (int)Math.Round((item.Pop * 100), 0),
                        Condition = item.Weather?.First().Description ?? "",
                        Icon = $"https://openweathermap.org/img/wn/{item.Weather?.First().Icon}@2x.png"
                    });

                response.HourlyForecast.AddRange(hourlyForecasts);

                // G�nl�k tahminler
                var dailyForecasts = forecast.List
                    .Where(item => item.Weather != null && item.Weather.Any() && item.Main != null)
                    .GroupBy(item => DateTime.Parse(item.Dt_txt ?? "").Date)
                    .Take(5)
                    .Select(group => new WeatherForecast
                    {
                        Date = group.Key,
                        MaxTemp = Math.Round(group.Max(item => item.Main?.Temp_max ?? 0), 1),
                        MinTemp = Math.Round(group.Min(item => item.Main?.Temp_min ?? 0), 1),
                        Condition = group.First().Weather?.First().Description ?? "",
                        Icon = $"https://openweathermap.org/img/wn/{group.First().Weather?.First().Icon}@2x.png",
                        ChanceOfRain = (int)Math.Round(group.Average(item => item.Pop * 100), 0)
                    });

                response.Forecast.AddRange(dailyForecasts);
            }

            return response;
        }

        // ? YEN�: UV verilerini map et
        private static UVData MapUVData(double uvIndex)
        {
            var uvData = new UVData { UVIndex = Math.Round(uvIndex, 1) };

            // UV seviyesi belirle
            if (uvIndex <= 2)
            {
                uvData.UVLevel = "D���k";
                uvData.UVDescription = "G�venli";
                uvData.UVAdvice = "G�ne� koruma gerekmez";
                uvData.UVColor = "success";
            }
            else if (uvIndex <= 5)
            {
                uvData.UVLevel = "Orta";
                uvData.UVDescription = "Dikkatli olun";
                uvData.UVAdvice = "G�ne� kremi kullan�n";
                uvData.UVColor = "warning";
            }
            else if (uvIndex <= 7)
            {
                uvData.UVLevel = "Y�ksek";
                uvData.UVDescription = "Korunun";
                uvData.UVAdvice = "�apka ve g�ne� kremi gerekli";
                uvData.UVColor = "orange";
            }
            else if (uvIndex <= 10)
            {
                uvData.UVLevel = "�ok Y�ksek";
                uvData.UVDescription = "�ok dikkat";
                uvData.UVAdvice = "G�lgede kal�n, uzun kollu giyinin";
                uvData.UVColor = "danger";
            }
            else
            {
                uvData.UVLevel = "A��r�";
                uvData.UVDescription = "Tehlikeli";
                uvData.UVAdvice = "D��ar� ��kmay�n";
                uvData.UVColor = "purple";
            }

            return uvData;
        }

        // ? YEN�: Hava kalitesi verilerini map et
        private static AirQualityData MapAirQualityData(AirQualityItem item)
        {
            var aqi = item.Main?.AQI ?? 1;
            var aqiData = new AirQualityData
            {
                AQI = aqi,
                CO = Math.Round(item.Components?.CO ?? 0, 2),
                NO = Math.Round(item.Components?.NO ?? 0, 2),
                NO2 = Math.Round(item.Components?.NO2 ?? 0, 2),
                O3 = Math.Round(item.Components?.O3 ?? 0, 2),
                SO2 = Math.Round(item.Components?.SO2 ?? 0, 2),
                PM2_5 = Math.Round(item.Components?.PM2_5 ?? 0, 2),
                PM10 = Math.Round(item.Components?.PM10 ?? 0, 2),
                NH3 = Math.Round(item.Components?.NH3 ?? 0, 2)
            };

            // AQI seviyesi belirle (1-5 skala)
            switch (aqi)
            {
                case 1:
                    aqiData.AQILevel = "�yi";
                    aqiData.AQIDescription = "Hava kalitesi tatmin edici";
                    aqiData.AQIColor = "success";
                    break;
                case 2:
                    aqiData.AQILevel = "Orta";
                    aqiData.AQIDescription = "Kabul edilebilir hava kalitesi";
                    aqiData.AQIColor = "primary";
                    break;
                case 3:
                    aqiData.AQILevel = "Orta K�t�";
                    aqiData.AQIDescription = "Hassas ki�iler etkilenebilir";
                    aqiData.AQIColor = "warning";
                    break;
                case 4:
                    aqiData.AQILevel = "K�t�";
                    aqiData.AQIDescription = "Sa�l�k problemi riski var";
                    aqiData.AQIColor = "danger";
                    break;
                case 5:
                    aqiData.AQILevel = "�ok K�t�";
                    aqiData.AQIDescription = "Acil sa�l�k uyar�s�";
                    aqiData.AQIColor = "dark";
                    break;
                default:
                    aqiData.AQILevel = "Bilinmiyor";
                    aqiData.AQIDescription = "Veri mevcut de�il";
                    aqiData.AQIColor = "secondary";
                    break;
            }

            return aqiData;
        }

        private static string GetWindDirection(int degrees)
        {
            var directions = new[] { "K", "KKD", "KD", "DKD", "D", "DGD", "GD", "GGD", "G", "GGB", "GB", "BGB", "B", "BBK", "BK", "KBK" };
            var index = (int)((degrees + 11.25) / 22.5) % 16;
            return directions[index];
        }
    }
}