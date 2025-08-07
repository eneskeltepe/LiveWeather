using System.Text.Json.Serialization;

namespace LiveWeather.Models
{
    public class WeatherData
    {
        public string? Location { get; set; }
        public string? Country { get; set; }
        public double Temperature { get; set; }
        public string? Condition { get; set; }
        public string? Icon { get; set; }
        public double FeelsLike { get; set; }
        public int Humidity { get; set; }
        public double WindSpeed { get; set; }
        public string? WindDirection { get; set; }
        public double Pressure { get; set; }
        public double UV { get; set; } // UV artýk double olacak
        public double Visibility { get; set; }
        public DateTime LastUpdated { get; set; }
    }

    public class WeatherForecast
    {
        public DateTime Date { get; set; }
        public double MaxTemp { get; set; }
        public double MinTemp { get; set; }
        public string? Condition { get; set; }
        public string? Icon { get; set; }
        public int ChanceOfRain { get; set; }
    }

    // ? YENÝ: Saatlik hava durumu verisi
    public class HourlyWeather
    {
        public DateTime DateTime { get; set; }
        public double Temperature { get; set; }
        public double FeelsLike { get; set; }
        public int Humidity { get; set; }
        public double WindSpeed { get; set; }
        public int ChanceOfRain { get; set; }
        public string? Condition { get; set; }
        public string? Icon { get; set; }
    }

    // ? YENÝ: UV Index verisi
    public class UVData
    {
        public double UVIndex { get; set; }
        public string UVLevel { get; set; } = string.Empty;
        public string UVDescription { get; set; } = string.Empty;
        public string UVAdvice { get; set; } = string.Empty;
        public string UVColor { get; set; } = string.Empty;
    }

    // ? YENÝ: Hava kalitesi verisi
    public class AirQualityData
    {
        public int AQI { get; set; } // Air Quality Index
        public string AQILevel { get; set; } = string.Empty;
        public string AQIDescription { get; set; } = string.Empty;
        public string AQIColor { get; set; } = string.Empty;
        public double CO { get; set; }    // Carbon monoxide
        public double NO { get; set; }    // Nitrogen monoxide
        public double NO2 { get; set; }   // Nitrogen dioxide
        public double O3 { get; set; }    // Ozone
        public double SO2 { get; set; }   // Sulphur dioxide
        public double PM2_5 { get; set; } // Fine particles matter
        public double PM10 { get; set; }  // Coarse particulate matter
        public double NH3 { get; set; }   // Ammonia
    }

    public class WeatherResponse
    {
        public WeatherData? Current { get; set; }
        public List<WeatherForecast>? Forecast { get; set; }
        public List<HourlyWeather>? HourlyForecast { get; set; } // ? YENÝ
        public UVData? UVIndex { get; set; } // ? YENÝ
        public AirQualityData? AirQuality { get; set; } // ? YENÝ
    }

    // ? YENÝ: UV Index API response
    public class UVResponse
    {
        [JsonPropertyName("value")]
        public double Value { get; set; }
        
        [JsonPropertyName("date_iso")]
        public string? DateISO { get; set; }
    }

    // ? YENÝ: Air Quality API response
    public class AirQualityResponse
    {
        [JsonPropertyName("list")]
        public List<AirQualityItem>? List { get; set; }
    }

    public class AirQualityItem
    {
        [JsonPropertyName("main")]
        public AQIMain? Main { get; set; }
        
        [JsonPropertyName("components")]
        public AQIComponents? Components { get; set; }
        
        [JsonPropertyName("dt")]
        public long Dt { get; set; }
    }

    public class AQIMain
    {
        [JsonPropertyName("aqi")]
        public int AQI { get; set; }
    }

    public class AQIComponents
    {
        [JsonPropertyName("co")]
        public double CO { get; set; }
        
        [JsonPropertyName("no")]
        public double NO { get; set; }
        
        [JsonPropertyName("no2")]
        public double NO2 { get; set; }
        
        [JsonPropertyName("o3")]
        public double O3 { get; set; }
        
        [JsonPropertyName("so2")]
        public double SO2 { get; set; }
        
        [JsonPropertyName("pm2_5")]
        public double PM2_5 { get; set; }
        
        [JsonPropertyName("pm10")]
        public double PM10 { get; set; }
        
        [JsonPropertyName("nh3")]
        public double NH3 { get; set; }
    }

    // Mevcut OpenWeatherMap modelleri...
    public class OpenWeatherMapResponse
    {
        [JsonPropertyName("name")]
        public string? Name { get; set; }
        
        [JsonPropertyName("sys")]
        public Sys? Sys { get; set; }
        
        [JsonPropertyName("main")]
        public Main? Main { get; set; }
        
        [JsonPropertyName("weather")]
        public List<Weather>? Weather { get; set; }
        
        [JsonPropertyName("wind")]
        public Wind? Wind { get; set; }
        
        [JsonPropertyName("clouds")]
        public Clouds? Clouds { get; set; }
        
        [JsonPropertyName("dt")]
        public long Dt { get; set; }
        
        [JsonPropertyName("visibility")]
        public double Visibility { get; set; }
    }

    public class ForecastResponse
    {
        [JsonPropertyName("list")]
        public List<ForecastItem>? List { get; set; }
        
        [JsonPropertyName("city")]
        public City? City { get; set; }
    }

    public class ForecastItem
    {
        [JsonPropertyName("dt")]
        public long Dt { get; set; }
        
        [JsonPropertyName("main")]
        public Main? Main { get; set; }
        
        [JsonPropertyName("weather")]
        public List<Weather>? Weather { get; set; }
        
        [JsonPropertyName("wind")]
        public Wind? Wind { get; set; }
        
        [JsonPropertyName("clouds")]
        public Clouds? Clouds { get; set; }
        
        [JsonPropertyName("rain")]
        public Rain? Rain { get; set; }
        
        [JsonPropertyName("dt_txt")]
        public string? Dt_txt { get; set; }
        
        [JsonPropertyName("pop")]
        public double Pop { get; set; } // Probability of precipitation
    }

    public class City
    {
        [JsonPropertyName("name")]
        public string? Name { get; set; }
        
        [JsonPropertyName("country")]
        public string? Country { get; set; }
    }

    public class Main
    {
        [JsonPropertyName("temp")]
        public double Temp { get; set; }
        
        [JsonPropertyName("feels_like")]
        public double Feels_like { get; set; }
        
        [JsonPropertyName("temp_min")]
        public double Temp_min { get; set; }
        
        [JsonPropertyName("temp_max")]
        public double Temp_max { get; set; }
        
        [JsonPropertyName("pressure")]
        public int Pressure { get; set; }
        
        [JsonPropertyName("humidity")]
        public int Humidity { get; set; }
    }

    public class Weather
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        
        [JsonPropertyName("main")]
        public string? Main { get; set; }
        
        [JsonPropertyName("description")]
        public string? Description { get; set; }
        
        [JsonPropertyName("icon")]
        public string? Icon { get; set; }
    }

    public class Wind
    {
        [JsonPropertyName("speed")]
        public double Speed { get; set; }
        
        [JsonPropertyName("deg")]
        public int Deg { get; set; }
        
        [JsonPropertyName("gust")]
        public double Gust { get; set; }
    }

    public class Clouds
    {
        [JsonPropertyName("all")]
        public int All { get; set; }
    }

    public class Rain
    {
        [JsonPropertyName("3h")]
        public double? ThreeH { get; set; }
    }

    public class Sys
    {
        [JsonPropertyName("country")]
        public string? Country { get; set; }
        
        [JsonPropertyName("sunrise")]
        public long Sunrise { get; set; }
        
        [JsonPropertyName("sunset")]
        public long Sunset { get; set; }
    }
}