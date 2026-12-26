namespace CKCharaDataEditor.Models.Pet
{
    public record PetTalentDefine
    {
        public PetTalentDefine(int id, long m_low, long m_high, string meleeRangeDisplayKey, string buffDisplayKey, string talentDescriptionKey, string meleeRangeValue, string buffRangeValue)
        {
            Id = id;
            TalentID = new AssetAddress() { MLow = m_low, MHigh = m_high };
            MeleeRangeDisplayKey = meleeRangeDisplayKey;
            BuffDisplayKey = buffDisplayKey;
            TalentDescriptionKey = talentDescriptionKey;
            MeleeRangeValue = meleeRangeValue;
            BuffValue = buffRangeValue;
        }

        public int Id { get; init; }
        public AssetAddress TalentID { get; init; } = new AssetAddress();
        public string MeleeRangeDisplayKey { get; init; }
        public string BuffDisplayKey { get; init; }
        public string TalentDescriptionKey { get; init; }
        public string MeleeRangeValue { get; init; }
        public string BuffValue { get; init; }
    }
}
