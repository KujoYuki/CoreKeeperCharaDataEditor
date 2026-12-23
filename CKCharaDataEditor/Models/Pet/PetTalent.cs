using System.Text.Json;
using System.Text.Json.Serialization;

namespace CKCharaDataEditor.Models.Pet
{
    public record PetTalent
    {
        [JsonPropertyName("petTalentID")]
        public AssetAddress TalentID { get; set; }

        [JsonPropertyName("Points")]
        public int Points { get; set; } = 0;

        //hack あとでAddressをPetResourceから明示的に取る
        public static readonly PetTalent Default = new(new AssetAddress() { MLow = -8744650608095991181, MHigh = 7313276361520989211 }, 0);

        [JsonConstructor]
        public PetTalent(AssetAddress talentID, int points)
        {
            TalentID = talentID;
            Points = points;
        }

        public PetTalent(string combinedJson)
        {
            var deserializedTalent = JsonSerializer.Deserialize<PetTalent>(combinedJson);
            if (deserializedTalent is null)
            {
                throw new ArgumentException("Invalid PetTalentFormat");
            }
            TalentID = deserializedTalent.TalentID;
            Points = deserializedTalent.Points;
        }

        public string ToJsonString()
        {
            return JsonSerializer.Serialize(this);
        }

        public override string ToString()
        {
            return ToJsonString();
        }
    }
}
