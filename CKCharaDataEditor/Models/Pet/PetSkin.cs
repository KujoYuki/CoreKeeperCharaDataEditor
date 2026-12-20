using System.Text.Json.Serialization;

namespace CKCharaDataEditor.Models.Pet
{
    public record PetSkin
    {
        [JsonPropertyName("skinID")]
        public AssetAddress SkinID { get; set; } = new();
    }
}
