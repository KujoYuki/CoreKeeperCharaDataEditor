namespace CKCharaDataEditor.Controls
{
    public sealed record PetTalentDefine(int Id, string DisplayName, string Description)
    {
        public override string ToString() => $"{Id},{DisplayName},{Description}";
    }
}
