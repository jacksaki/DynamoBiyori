using System.Text.Json.Serialization;
using System.Windows.Media;
using DynamoBiyori.Models;

namespace DynamoBiyori.Services
{
    public class ColorConfig
    {
        [JsonPropertyName("scheme")]
        public ColorScheme Scheme { get; set; }
        [JsonPropertyName("color")]
        public Color? Color { get; set; }
    }
}
