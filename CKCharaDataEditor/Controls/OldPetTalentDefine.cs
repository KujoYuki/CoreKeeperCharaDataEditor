namespace CKCharaDataEditor.Controls
{
    [Obsolete]
    public sealed record OldPetTalentDefine(int Id, string DisplayName, string Description)
    {
        [Obsolete("Use PetTalentDefine(int id, long m_low, long m_high, string meleeRangeDisplayKey, string buffDisplayKey, string talentDescriptionKey, string meleeRangeValue, string buffRangeValue) instead.")]
        public override string ToString() => $"{Id},{DisplayName},{Description}";
    }
}
