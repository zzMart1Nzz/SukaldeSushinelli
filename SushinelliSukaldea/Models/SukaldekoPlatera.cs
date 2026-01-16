using System.Text.Json.Serialization;

namespace SushinelliSukaldea.Models
{
    public sealed class SukaldekoPlatera
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("plateraId")]
        public int PlateraId { get; set; }

        [JsonPropertyName("plateraIzena")]
        public string PlateraIzena { get; set; } = "";

        [JsonPropertyName("mahaiaIzena")]
        public string MahaiaIzena { get; set; } = "";

        [JsonPropertyName("argazkiaUrl")]
        public string ArgazkiaUrl { get; set; } = "";

        [JsonPropertyName("eskaeraId")]
        public int? EskaeraId { get; set; }
    }
}
