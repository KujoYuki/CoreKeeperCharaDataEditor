using System.ComponentModel;

namespace CKCharaDataEditor.Controls
{
    public partial class PetTalentControl : UserControl
    {
        private bool _initialized;
        private string[]? _options;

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

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectedIndex => _initialized ? petTalentComboBox.SelectedIndex : -1;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsChecked => petTalentCheckBox.Checked;

        public void LoadTalent(string[] options, int selectedIndex, bool isChecked)
        {
            ArgumentNullException.ThrowIfNull(options);
            if (options.Length == 0 || options.Any(string.IsNullOrEmpty))
            {
                throw new ArgumentException($"タレント候補が読み込めていません。\nSlotNo:{SlotNo}", nameof(options));
            }
            if (selectedIndex < 0 || selectedIndex >= options.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(selectedIndex));
            }

            bool completed = false;
            try
            {
                if (!ReferenceEquals(_options, options))
                {
                    petTalentComboBox.BeginUpdate();
                    try
                    {
                        petTalentComboBox.Items.Clear();
                        petTalentComboBox.Items.AddRange(options);
                        _options = options;
                    }
                    finally
                    {
                        petTalentComboBox.EndUpdate();
                    }
                }
                petTalentComboBox.SelectedIndex = selectedIndex;
                petTalentCheckBox.Checked = isChecked;
                completed = true;
            }
            finally
            {
                if (!completed)
                {
                    _initialized = false;
                    _options = null;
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
