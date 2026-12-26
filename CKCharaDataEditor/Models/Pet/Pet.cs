using CKCharaDataEditor.Models.Items;
using CKCharaDataEditor.Resources;
using System.Text.Json;

namespace CKCharaDataEditor.Models.Pet
{
    public record Pet : Item
    {
        public static readonly new Pet Default = new(new Item((int)PetType.PetDog, 0, 0, 0, PetType.PetDog.ToString(), PetResource.DefaultPetAuxData));

        #region Properties

        public PetType Type
        {
            get
            {
                return (PetType)objectID;
            }
            set
            {
                objectID = (int)value;
            }
        }

        public PetBattleType BattleType
        {
            get
            {
                return PetResource.BattleType[Type];
            }
        }

        public int Exp
        {
            get
            {
                return amount;
            }
            set
            {
                amount = value;
            }
        }

        public string Name
        {
            get
            {
                return DisplayName;
            }
            set
            {
                DisplayName = value;
            }
        }

        public PetSkin Skin
        {
            get
            {
                string skin = Aux.AuxPrefabManager.GetData(AuxHash.PetGroupHash, AuxHash.PetColorNewHash)!.FirstOrDefault()!;
                return JsonSerializer.Deserialize<PetSkin>(skin, StaticResource.SerializerOption)!;
            }
            set
            {
                Aux.AuxPrefabManager.UpdateData(AuxHash.PetGroupHash, AuxHash.PetColorNewHash, new[] { JsonSerializer.Serialize(value, StaticResource.SerializerOption) });
            }
        }

        public List<PetTalent> Talents
        {
            get
            {
                return Aux.AuxPrefabManager.GetData(AuxHash.PetGroupHash, AuxHash.PetTalentsNewHash)!
                    .Select(str => new PetTalent(str)).ToList();
            }
            set
            {
                Aux.AuxPrefabManager.UpdateData(AuxHash.PetGroupHash, AuxHash.PetTalentsNewHash,
                    value.Select(t => t.ToJsonString()));
            }
        }
        #endregion
        public static bool IsPet(int objectId)
        {
            return Enum.GetValues<PetType>().Cast<int>().Contains(objectId);
        }

        public Pet(Item item) : base(item) { }
    }
}
