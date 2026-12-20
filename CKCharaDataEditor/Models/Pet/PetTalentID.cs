using System.Text.Json.Serialization;

namespace CKCharaDataEditor.Models.Pet
{
    public record PetTalentID
    {
        [JsonPropertyName("petTalentID")]
        public AssetAddress TalentId { get; set; } = new();
    }
}
