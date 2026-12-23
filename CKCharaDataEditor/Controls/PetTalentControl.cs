using CKCharaDataEditor.Models.Pet;
using System.ComponentModel;

namespace CKCharaDataEditor.Controls
{
    public partial class PetTalentControl : UserControl
    {
        private bool _initialized;
        private PetBattleType _battleType = PetBattleType.Undefined;

        public PetTalentControl()
        {
            InitializeComponent();
            petTalentComboBox.FormattingEnabled = true;
            petTalentComboBox.Format += petTalentComboBox_Format;
            SlotNo = 0;
            petTalentCheckBox.Enabled = false;
            petTalentComboBox.Enabled = false;
        }

        // hack Copilotが出したコードなので人がレビューすること
        private void petTalentComboBox_Format(object? sender, ListControlConvertEventArgs e)
        {
            if (e.ListItem is PetTalentDefine talentDefine)
            {
                e.Value = talentDefine.DisplayName(_battleType);
            }
        }

        private int _slotNo;
        [DefaultValue(0)]
        public int SlotNo
        {
            get => _slotNo;
            set
            {
                _slotNo = value;
                petTalentCheckBox.Text = $"タレント {value + 1}";
            }
        }

        /// <summary>
        /// 選択中のタレント
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public PetTalent Talent
        {
            get
            {
                if (petTalentComboBox.SelectedItem is not PetTalentDefine talentDefine)
                {
                    throw new InvalidOperationException("タレントが初期化されていません。");
                }
                return new PetTalent(talentDefine.TalentID, petTalentCheckBox.Checked ? 1 : 0);
            }
        }

        public void LoadTalent(IReadOnlyCollection<PetTalentDefine> options, PetTalent talent, PetBattleType battleType)
        {
            ArgumentNullException.ThrowIfNull(options);
            ArgumentNullException.ThrowIfNull(talent);
            if (battleType is not (PetBattleType.Melee or PetBattleType.Range or PetBattleType.Buff))
            {
                throw new ArgumentOutOfRangeException(nameof(battleType), battleType, "未定義のPetBattleTypeです。");
            }

            var items = options.ToArray();
            if (items.Length == 0 || items.Any(option => option is null) ||
                items.Select(option => option.TalentID).Distinct().Count() != items.Length)
            {
                throw new ArgumentException("タレント候補は空でなく、TalentIDが一意である必要があります。", nameof(options));
            }
            int selectedIndex = Array.FindIndex(items, option => option.TalentID == talent.TalentID);
            if (selectedIndex < 0)
            {
                throw new ArgumentException($"タレントID ({talent.TalentID.MLow}, {talent.TalentID.MHigh}) に対応する候補がありません。", nameof(talent));
            }

            bool optionsChanged = _battleType != battleType ||
                !petTalentComboBox.Items.Cast<PetTalentDefine>().SequenceEqual(items);
            _battleType = battleType;
            bool completed = false;
            try
            {
                if (optionsChanged)
                {
                    petTalentComboBox.BeginUpdate();
                    try
                    {
                        petTalentComboBox.Items.Clear();
                        petTalentComboBox.Items.AddRange(items);
                        petTalentComboBox.SelectedIndex = selectedIndex;
                    }
                    finally
                    {
                        petTalentComboBox.EndUpdate();
                    }
                }
                else if (petTalentComboBox.SelectedIndex != selectedIndex)
                {
                    petTalentComboBox.SelectedIndex = selectedIndex;
                }
                petTalentCheckBox.Checked = talent.Points == 1;
                completed = true;
            }
            finally
            {
                if (!completed)
                {
                    _initialized = false;
                    petTalentCheckBox.Enabled = false;
                    petTalentComboBox.Enabled = false;
                }
            }
            if (!_initialized)
            {
                petTalentCheckBox.Enabled = true;
                petTalentComboBox.Enabled = true;
                _initialized = true;
            }
        }

        public override string ToString()
        {
            return SlotNo + Talent.ToString();
        }
    }
}
