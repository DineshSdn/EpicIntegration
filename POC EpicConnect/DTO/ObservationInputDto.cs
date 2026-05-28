using Newtonsoft.Json;

namespace POC_EpicConnect.DTO
{
    public class ObservationInputDto
    {
        public string MRN { get; set; }

        [JsonProperty("category")]
        public string Category { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("value")]
        public double Value { get; set; }

        [JsonProperty("unit")]
        public string Unit { get; set; }

        [JsonProperty("effectiveDateTime")]
        public DateTime EffectiveDateTime { get; set; }

        [JsonProperty("note")]
        public string Note { get; set; }
    }
}
