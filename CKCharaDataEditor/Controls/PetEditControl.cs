using CKCharaDataEditor.Models.ItemAux;
using CKCharaDataEditor.Models.Items;
using CKCharaDataEditor.Models.Pet;
using CKCharaDataEditor.Resources;
using System.ComponentModel;
using System.Data;

namespace CKCharaDataEditor.Controls
{
    public partial class PetEditControl : UserControl
    {
        #region Const
        private const int TalentSlotCount = 9;
        const string TalentPrefix = "PetTalents/";
        const string TalentDescriptionPrefix = "Conditions/";
        const string BuffsOwnerPrefix = "buffsOwner";   // {0} を含んでいる
        const string DisplayFormat = "{0}, {1}, {2}";
        #endregion
        private FileManager _fileManager => FileManager.Instance;
        private bool _loadingPet;
        private int _auxIndex;
        private PetTalentDefine[] _talentOptions = [];
        private string[] _talentDisplayNames = [];

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Pet PetItem
        {
            get => AssemblePetParameters();
            set => LoadPet(value);
        }

        private void InitializePetKindComboBox()
        {
            petKindComboBox.Items.Clear();
            var petKinds = Enum.GetValues<PetType>().Select(kind =>
            {
                int objectId = (int)kind;
                string displayPetTypeName = _fileManager.ItemCatalog.ById.TryGetValue(objectId, out var catalogItem) && !string.IsNullOrEmpty(catalogItem.DisplayString)
                    ? catalogItem.DisplayString
                    : kind.ToString();
                return displayPetTypeName;
            });
            petKindComboBox.Items.AddRange(petKinds.ToArray());
        }

        public PetEditControl()
        {
            InitializeComponent();
            Enabled = false;
        }

        /// <summary>
        /// ペットの色表示の初期化
        /// </summary>
        private void InitializePetColorComboBox(PetType petType)
        {
            petColorComboBox.Items.Clear();

            var colors = PetResource.PetColorDifine.Where(entry => entry.Type == petType)
                .OrderBy(entry=>entry.Index)
                .Select(entry => entry.Disp)
                .ToArray();
            petColorComboBox.Items.AddRange(colors);

            petColorComboBox.SelectedIndex = 0;
        }

        private void UpdateBattleTypeDisplay(PetBattleType battleType)
        {
            battleTypeLabel.Text = battleType switch
            {
                PetBattleType.Melee => "近接",
                PetBattleType.Range => "遠距離",
                PetBattleType.Buff => "補助",
                _ => throw new InvalidOperationException("未定義のPetBattleTypeです"),
            };
        }

        private List<PetTalentControl> GetOrderedTalentControls()
        {
            return petTalentTableLayoutPanel.Controls.OfType<PetTalentControl>()
                .OrderBy(c => c.SlotNo)
                .ToList();
        }

        /// <summary>
        /// 全PetTalentの表示名を取得、セットする
        /// </summary>
        private void EnsureTalentDisplayNames(PetBattleType battleType)
        {
            var options = PetResource.AllDefinedPetTalents.ToArray();
            var translations = _fileManager.LanguageResource;

            bool isBuff = battleType is PetBattleType.Buff;
            string[] displayNames = options.Select(talent =>
            {
                string nameKey = TalentPrefix + (isBuff ? talent.BuffDisplayKey : talent.MeleeRangeDisplayKey);
                string descriptionKey = TalentDescriptionPrefix + talent.TalentDescriptionKey;
                string name = Translate(nameKey);
                string description = string.Format(Translate(descriptionKey),
                    isBuff ? talent.BuffValue : talent.MeleeRangeValue);
                if (isBuff)
                {
                    // バフ系のタレントは、説明文の先頭に「飼い主へのバフ：」を付与する
                    description = string.Format(Translate(BuffsOwnerPrefix), description);
                }
                return string.Format(DisplayFormat, talent.Id, name, description);
            }).ToArray();

            _talentOptions = options;
            _talentDisplayNames = displayNames;
        }

        private string Translate(string key)
        {
            return _fileManager.LanguageResource.TryGetValue(key, out string? value) && !string.IsNullOrEmpty(value) ? value : key;
        }

        private int FindTalentIndex(PetTalent talent)
        {
            int index = Array.FindIndex(_talentOptions, option => option.TalentID == talent.TalentID);
            if (index < 0)
            {
                throw new ArgumentException($"タレントID ({talent.TalentID.MLow}, {talent.TalentID.MHigh}) に対応する候補がありません。", nameof(talent));
            }
            return index;
        }

        private PetTalent GetTalent(PetTalentControl control)
        {
            int index = control.SelectedIndex;
            if (index < 0 || index >= _talentOptions.Length)
            {
                throw new InvalidOperationException("タレントが初期化されていません。");
            }
            return new PetTalent(_talentOptions[index].TalentID, control.IsChecked ? 1 : 0);
        }

        private void UpdateTalentControls(PetBattleType battleType)
        {
            var controls = GetOrderedTalentControls();
            var talents = controls.Select(control => control.SelectedIndex < 0 ? null : GetTalent(control)).ToArray();
            if (talents.All(talent => talent is null))
            {
                return;
            }
            EnsureTalentDisplayNames(battleType);
            for (int i = 0; i < controls.Count; i++)
            {
                if (talents[i] is PetTalent talent)
                {
                    controls[i].LoadTalent(_talentDisplayNames, FindTalentIndex(talent), talent.Points == 1);
                }
            }
        }

        public void LoadPetKind()
        {
            int selectedIndex = petKindComboBox.SelectedIndex;
            petKindComboBox.BeginUpdate();
            _loadingPet = true;
            try
            {
                InitializePetKindComboBox();
                petKindComboBox.SelectedIndex = selectedIndex;
                if (selectedIndex >= 0)
                {
                    PetType selectedPetType = Enum.GetValues<PetType>()[selectedIndex];
                    UpdateTalentControls(PetResource.BattleType[selectedPetType]);
                }
            }
            finally
            {
                _loadingPet = false;
                petKindComboBox.EndUpdate();
            }
        }

        public void LoadPet(Pet petItem)
        {
            bool completed = false;
            try
            {
                if (!Pet.IsPet(petItem.objectID))
                {
                    petItem = Pet.Default;
                }

                UpdateBattleTypeDisplay(petItem.BattleType);
                _loadingPet = true;
                try
                {
                    petKindComboBox.SelectedIndex = Array.IndexOf(Enum.GetValues<PetType>(), petItem.Type);
                }
                finally
                {
                    _loadingPet = false;
                }
                petExpNumeric.Value = petItem.Exp;
                InitializePetColorComboBox(petItem.Type);
                var skinIdToIndex = PetResource.PetColorDifine.Where(entry => entry.Type == petItem.Type)
                    .Select((entry, index) => (entry.SkinId, index))
                    .ToDictionary(tuple => tuple.SkinId, tuple => tuple.index);
                int colorIndex = 0;
                try
                {
                    colorIndex = skinIdToIndex.TryGetValue(petItem.Skin.SkinID, out var index) ? index : 0;
                }
                catch
                {
                    MessageBox.Show(PetResource.FormatErrorMessage, "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                petColorComboBox.SelectedIndex = colorIndex;
                petNameTextBox.Text = petItem.Name;
                LoadPetTalents(petItem.Talents, petItem.BattleType);
                _auxIndex = petItem.Aux.index;
                completed = true;
            }
            finally
            {
                if (!completed)
                {
                    Enabled = false;
                }
            }
            if (!Enabled)
            {
                Enabled = true;
            }
        }

        private void LoadPetTalents(List<PetTalent> talents, PetBattleType battleType)
        {
            var talentControls = GetOrderedTalentControls();
            EnsureTalentDisplayNames(battleType);
            int[] selectedIndices = talents.Select(FindTalentIndex).ToArray();
            for (int i = 0; i < TalentSlotCount; i++)
            {
                talentControls[i].LoadTalent(_talentDisplayNames, selectedIndices[i], talents[i].Points == 1);
            }
        }

        private void petKindComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_loadingPet || petKindComboBox.SelectedIndex < 0)
            {
                return;
            }
            var allPetTypes = Enum.GetValues<PetType>();
            PetType selectedPetType = allPetTypes[petKindComboBox.SelectedIndex];

            PetBattleType battleType = PetResource.BattleType[selectedPetType];

            UpdateBattleTypeDisplay(battleType);
            InitializePetColorComboBox(selectedPetType);
            UpdateTalentControls(battleType);
        }

        private List<PetTalent> GeneratePetTalentLists()
        {
            return GetOrderedTalentControls()
                .Select(GetTalent)
                .ToList();
        }

        private Pet AssemblePetParameters()
        {
            var allPetTypes = Enum.GetValues<PetType>();

            int objectID = (int)allPetTypes[petKindComboBox.SelectedIndex];
            PetType petType = allPetTypes[petKindComboBox.SelectedIndex];
            int petExp = (int)petExpNumeric.Value;
            string keyName = Enum.GetNames<PetType>()[petKindComboBox.SelectedIndex];
            var petTalents = GeneratePetTalentLists();
            AssetAddress skin = PetResource.PetColorDifine.Where(entry => entry.Type == petType)
                .OrderBy(entry => entry.Index)
                .Where(entry => entry.Index == petColorComboBox.SelectedIndex)
                .FirstOrDefault().SkinId; ;
            ItemAuxData auxData = new(_auxIndex, AuxPrefabManager.CreatePet(petNameTextBox.Text, new() { SkinID = skin }, petTalents));

            return new(new Item(objectID, petExp, 0, 0, keyName, auxData));
        }

        private void petNameTextBox_TextChanged(object sender, EventArgs e)
        {
            StaticResource.SanitizeTextBoxText(sender, e);
        }
    }
}
