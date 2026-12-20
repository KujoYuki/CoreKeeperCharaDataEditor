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
        private const int TalentSlotCount = 9;
        private bool _loadingPet;
        private Pet? _pet;
        private PetType? _colorPetType;

        public PetEditControl()
        {
            InitializeComponent();
            Enabled = false;
        }

        private PetBattleType _battleType = PetBattleType.Undefined;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Pet PetItem
        {
            get
            {
                return AssemblePetParameters();
            }
            set => LoadPet(value);
        }

        private void InitializePetKindComboBox(ItemCatalogCollection catalog)
        {
            petKindComboBox.Items.Clear();
            var petKinds = Enum.GetValues<PetType>();
            foreach (var petKind in petKinds)
            {
                int objectId = (int)petKind;
                petKindComboBox.Items.Add(
                    catalog.ById.TryGetValue(objectId, out var catalogItem) && !string.IsNullOrEmpty(catalogItem.DisplayString)
                        ? catalogItem.DisplayString
                        : petKind.ToString()
                );
            }
        }

        /// <summary>
        /// ペットの色表示の初期化
        /// </summary>
        /// <param name="petType"></param>
        private void InitializePetColorComboBox(PetType petType)
        {
            if (_colorPetType == petType)
            {
                return;
            }
            _colorPetType = null;
            petColorComboBox.Items.Clear();

            var colors = PetResource.PetColorDifine.Where(entry => entry.Type == petType)
                .OrderBy(entry=>entry.Index)
                .Select(entry => entry.Disp)
                .ToArray();
            petColorComboBox.Items.AddRange(colors);

            petColorComboBox.SelectedIndex = 0;
            _colorPetType = petType;
        }

        private void UpdateBattleType(PetType petType)
        {
            _battleType = PetResource.BattleType[petType];
            battleTypeLabel.Text = _battleType switch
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

        private List<PetTalentDefine> GetTalentOptions()
        {
            return _battleType switch
            {
                PetBattleType.Melee or PetBattleType.Range => PetResource.TalentDescriptionDict
                    .Select(entry => new PetTalentDefine(entry.Id, entry.MeleeRangeDisplayName, entry.MeleeRangeDescription)).ToList(),
                PetBattleType.Buff => PetResource.TalentDescriptionDict
                    .Select(entry => new PetTalentDefine(entry.Id, entry.BuffDisplayName, entry.BuffDescription)).ToList(),
                _ => throw new InvalidOperationException("未定義のPetBattleTypeです"),
            };
        }

        private void UpdateTalentControlsBattleType()
        {
            var options = GetTalentOptions();
            foreach (var talentControl in GetOrderedTalentControls())
            {
                talentControl.LoadTalent(options, talentControl.Talent);
            }
        }

        public void LoadPetKind(ItemCatalogCollection catalog)
        {
            ArgumentNullException.ThrowIfNull(catalog);
            int selectedIndex = petKindComboBox.SelectedIndex;
            petKindComboBox.BeginUpdate();
            _loadingPet = true;
            try
            {
                InitializePetKindComboBox(catalog);
                petKindComboBox.SelectedIndex = selectedIndex;
            }
            finally
            {
                _loadingPet = false;
                petKindComboBox.EndUpdate();
            }
        }

        public void LoadPet(Pet petItem)
        {
            ArgumentNullException.ThrowIfNull(petItem);
            bool completed = false;
            try
            {
                if (!Pet.IsPet(petItem.objectID))
                {
                    petItem = Pet.Default;
                }

                PetType petType = petItem.Type;
                UpdateBattleType(petType);
                _loadingPet = true;
                try
                {
                    petKindComboBox.SelectedIndex = Array.IndexOf(Enum.GetValues<PetType>(), petType);
                }
                finally
                {
                    _loadingPet = false;
                }
                petExpNumeric.Value = petItem.Exp;
                InitializePetColorComboBox(petType);
                var skinIdToIndex = PetResource.PetColorDifine.Where(entry => entry.Type == petType)
                    .Select((entry, index) => (entry.SkinId, index))
                    .ToDictionary(tuple => tuple.SkinId, tuple => tuple.index);
                petColorComboBox.SelectedIndex = skinIdToIndex.TryGetValue(petItem.Skin.SkinID, out var index) ? index : 0;
                petNameTextBox.Text = petItem.Name;
                LoadPetTalents(petItem.Talents);
                _pet = petItem;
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

        private void LoadPetTalents(List<PetTalent> talents)
        {
            var talentControls = GetOrderedTalentControls();
            if (talentControls.Count != TalentSlotCount || talents.Count != TalentSlotCount ||
                !talentControls.Select(control => control.SlotNo).SequenceEqual(Enumerable.Range(0, TalentSlotCount)))
            {
                throw new InvalidOperationException("ペットのタレントスロットは0から8までの9個である必要があります。");
            }
            var options = GetTalentOptions();
            for (int i = 0; i < TalentSlotCount; i++)
            {
                talentControls[i].LoadTalent(options, talents[i]);
            }
        }

        private void petKindComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_loadingPet || petKindComboBox.SelectedIndex < 0)
            {
                return;
            }
            var allPetTypes = Enum.GetValues<PetType>();
            var selectedPetType = allPetTypes[petKindComboBox.SelectedIndex];

            UpdateBattleType(selectedPetType);
            UpdateTalentControlsBattleType();
            InitializePetColorComboBox(selectedPetType);
        }

        private List<PetTalent> GeneratePetTalentLists()
        {
            return GetOrderedTalentControls()
                .Select(control => control.Talent)
                .ToList();
        }

        private Pet AssemblePetParameters()
        {
            var allPetTypes = Enum.GetValues<PetType>();

            int auxIndex = (_pet ?? throw new InvalidOperationException("ペットが初期化されていません。")).Aux.index;
            int objectID = (int)allPetTypes[petKindComboBox.SelectedIndex];
            int petExp = (int)petExpNumeric.Value;
            string keyName = Enum.GetNames<PetType>()[petKindComboBox.SelectedIndex];
            var petTalents = GeneratePetTalentLists();
            ItemAuxData auxData = new(auxIndex, AuxPrefabManager.CreatePet(petNameTextBox.Text, petColorComboBox.SelectedIndex, petTalents));

            return new(new Item(objectID, petExp, 0, 0, keyName, auxData));
        }

        private void petNameTextBox_TextChanged(object sender, EventArgs e)
        {
            StaticResource.SanitizeTextBoxText(sender, e);
        }
    }
}
