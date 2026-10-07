using CKCharaDataEditor.Models.Items;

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

        public PetColor Color
        {
            get
            {
                string colorNum = Aux.AuxPrefabManager.GetData(AuxHash.PetGroupHash, AuxHash.PetColorHash)!.FirstOrDefault()!;
                return (PetColor)Convert.ToInt32(colorNum);
            }
            set
            {
                Aux.AuxPrefabManager.UpdateData(AuxHash.PetGroupHash, AuxHash.PetColorHash, [((int)value).ToString()]);
            }
        }

        public List<PetTalent> Talents
        {
            get
            {
                return Aux.AuxPrefabManager.GetData(AuxHash.PetGroupHash, AuxHash.PetTalentsHash)!
                    .Select(str => new PetTalent(str)).ToList();
            }
            set
            {
                Aux.AuxPrefabManager.UpdateData(AuxHash.PetGroupHash, AuxHash.PetTalentsHash,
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
