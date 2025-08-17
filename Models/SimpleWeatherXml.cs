using System.Xml.Serialization;

namespace WebApplication1.Models
{
    // Minimal XML Response Model for OpenWeatherMap API
    [XmlRoot("current")]
    public class SimpleWeatherXmlResponse
    {
        [XmlElement("city")]
        public SimpleCity? City { get; set; }
        
        [XmlElement("temperature")]
        public SimpleTemperature? Temperature { get; set; }
        
        [XmlElement("feels_like")]
        public SimpleFeelsLike? FeelsLike { get; set; }
        
        [XmlElement("humidity")]
        public SimpleHumidity? Humidity { get; set; }
        
        [XmlElement("pressure")]
        public SimplePressure? Pressure { get; set; }
        
        [XmlElement("wind")]
        public SimpleWind? Wind { get; set; }
        
        [XmlElement("clouds")]
        public SimpleClouds? Clouds { get; set; }
        
        [XmlElement("weather")]
        public SimpleWeather? Weather { get; set; }
    }

    public class SimpleCity
    {
        [XmlAttribute("name")]
        public string? Name { get; set; }
        
        [XmlElement("country")]
        public string? Country { get; set; }
    }

    public class SimpleTemperature
    {
        [XmlAttribute("value")]
        public double? Value { get; set; }
        
        [XmlAttribute("unit")]
        public string? Unit { get; set; }
    }

    public class SimpleFeelsLike
    {
        [XmlAttribute("value")]
        public double? Value { get; set; }
        
        [XmlAttribute("unit")]
        public string? Unit { get; set; }
    }

    public class SimpleHumidity
    {
        [XmlAttribute("value")]
        public int? Value { get; set; }
        
        [XmlAttribute("unit")]
        public string? Unit { get; set; }
    }

    public class SimplePressure
    {
        [XmlAttribute("value")]
        public int? Value { get; set; }
        
        [XmlAttribute("unit")]
        public string? Unit { get; set; }
    }

    public class SimpleWind
    {
        [XmlElement("speed")]
        public SimpleSpeed? Speed { get; set; }
        
        [XmlElement("direction")]
        public SimpleDirection? Direction { get; set; }
    }

    public class SimpleSpeed
    {
        [XmlAttribute("value")]
        public double? Value { get; set; }
        
        [XmlAttribute("unit")]
        public string? Unit { get; set; }
    }

    public class SimpleDirection
    {
        [XmlAttribute("value")]
        public int? Value { get; set; }
    }

    public class SimpleClouds
    {
        [XmlAttribute("value")]
        public int? Value { get; set; }
    }

    public class SimpleWeather
    {
        [XmlAttribute("value")]
        public string? Value { get; set; }
        
        [XmlAttribute("icon")]
        public string? Icon { get; set; }
    }
}

