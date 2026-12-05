using System.Text.Json.Serialization;

namespace CKCharaDataEditor.Models.Pet
{
    public record AssetAddress
    {
        [JsonPropertyName("m_low")]
        public long MLow { get; set; }

        [JsonPropertyName("m_high")]
        public long MHigh { get; set; }
    }
}
