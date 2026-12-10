using System.Text.Json.Serialization;

namespace csm.Server.DTO
{
    public class Puuid
    {
        [JsonPropertyName("puuid")]
        public required string PuuidId { get; set; }

        public string? GameName { get; set; }

        public string? TagLine { get; set; }
    }
}
