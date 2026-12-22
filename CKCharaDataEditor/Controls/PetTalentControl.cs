using CKCharaDataEditor.Models.Pet;
using System.ComponentModel;

namespace CKCharaDataEditor.Controls
{
    public partial class PetTalentControl : UserControl
    {
        private bool _initialized;

        public PetTalentControl()
        {
            InitializeComponent();
            SlotNo = 0;
            petTalentCheckBox.Enabled = false;
            petTalentComboBox.Enabled = false;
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
                if (petTalentComboBox.SelectedItem is not OldPetTalentDefine talentDefine)
                {
                    throw new InvalidOperationException("タレントが初期化されていません。");
                }
                return new PetTalent(talentDefine.Id, petTalentCheckBox.Checked ? 1 : 0);
            }
        }

        public void LoadTalent(IReadOnlyCollection<PetTalentDefine> options, PetTalent talent)
        {
            ArgumentNullException.ThrowIfNull(options);
            ArgumentNullException.ThrowIfNull(talent);

            var items = options.ToArray();
            if (items.Length == 0 || items.Any(option => option is null))
            {
                throw new ArgumentException("タレント候補は空でなく、IDが一意である必要があります。", nameof(options));
            }
            // todo : ここでのタレントIDは、PetResourceのPetTalentsのIndexではなく、AssetAddressのIdを使用するように変更する必要があります。
            // 未選択を保存時の従来の既定値に揃える。
            int talentId = talent.Talent == -1 ? 2 : talent.Talent;
            int selectedIndex = Array.FindIndex(items, option => option.Id == talentId);
            if (selectedIndex < 0)
            {
                throw new ArgumentException($"タレントID {talent.Talent} に対応する候補がありません。", nameof(talent));
            }

            bool optionsChanged = !petTalentComboBox.Items.Cast<OldPetTalentDefine>().SequenceEqual(items);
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
    }
}
