namespace CKCharaDataEditor.Models.Pet
{
    public record PetTalentDefine
    {
        FileManager _fileManager = FileManager.Instance;

        const string TalentPrefix = "PetTalents/";
        const string TalentDescriptionPrefix = "Conditions/";
        const string BuffsOwnerPrefix = "buffsOwner";   // {0} を含んでいる
        const string UndifinedDisplayString = "Undefined";
        static string BuffsOwnerDisplayString = string.Empty;
        const string DisplayFormat = "{0}, {1}, {2}";


        public PetTalentDefine(int id, long m_low, long m_high, string meleeRangeDisplayKey, string buffDisplayKey, string talentDescriptionKey, string meleeRangeValue, string buffRangeValue)
        {
            Id = id;
            TalentID = new AssetAddress() { MLow = m_low, MHigh = m_high };
            MeleeRangeDisplayName = _fileManager.ItemCatalog.ByKey.TryGetValue(TalentPrefix + meleeRangeDisplayKey, out var meleeRangeItem) ? meleeRangeItem.DisplayString : UndifinedDisplayString;
            GetBuffsOwnerDisplayString();
            string buffDisplayName = _fileManager.ItemCatalog.ByKey.TryGetValue(TalentPrefix + buffDisplayKey, out var buffItem) ? buffItem.DisplayString : UndifinedDisplayString;
            BuffDisplayName = string.Format(BuffsOwnerDisplayString, buffDisplayName);
            _talentDescriptionBase = _fileManager.ItemCatalog.ByKey.TryGetValue(TalentDescriptionPrefix + talentDescriptionKey, out var talentDescriptionItem) ? talentDescriptionItem.DisplayString : UndifinedDisplayString;
            _meleeRangeValue = meleeRangeValue;
            _buffValue = buffRangeValue;
        }

        private string GetBuffsOwnerDisplayString()
        {
            if (string.IsNullOrEmpty(BuffsOwnerDisplayString))
            {
                BuffsOwnerDisplayString = _fileManager.ItemCatalog.ByKey.TryGetValue(BuffsOwnerPrefix, out var buffsOwnerItem) ? buffsOwnerItem.DisplayString : UndifinedDisplayString;
            }
            return BuffsOwnerDisplayString;
        }

        public int Id { get; init; }
        public AssetAddress TalentID { get; init; } = new AssetAddress();

        private string? MeleeRangeDisplayName { get; init; } = string.Empty;

        private string? BuffDisplayName { get; init; } = string.Empty;

        private string _talentDescriptionBase = string.Empty;
        private string _meleeRangeValue = string.Empty;
        private string _buffValue = string.Empty;
        private string MeleeRangeDescription
        {
            get 
            {
                return string.Format(_talentDescriptionBase, _meleeRangeValue);
            }
        }
        private string BuffRangeDescription
        {
            get
            {
                return string.Format(_talentDescriptionBase, _buffValue);
            }
        }

        public string DisplayName(PetBattleType battleType)
        {   
            return battleType switch
            {
                PetBattleType.Melee or PetBattleType.Range => string.Format(DisplayFormat, Id, MeleeRangeDisplayName, MeleeRangeDescription),
                PetBattleType.Buff => string.Format(DisplayFormat, Id, BuffDisplayName, BuffRangeDescription),
                _ => throw new InvalidOperationException("未定義のPetBattleTypeです"),
            };
        }
    }
}
