using CKCharaDataEditor.Models.Items;
using System.Data;
using System.Diagnostics;
using System.Text;

namespace CKCharaDataEditor.Forms
{
    public partial class DropForm : Form
    {
        FileManager _fileManager => FileManager.Instance;
        List<LootTable> _lootTables = [];
        SearchForm? _searchForm = null;
        Func<int, double>? CalculateChancePerRoll;    // ドロップ期待値計算式(n回やって少なくともm個取得できる)
        const double DropUpperLimit = 0.9;      // 複数回シミュレートにおける計算上限確率
        List<int> _searchResultIndexes = [];    // 検索結果のドロップテーブルインデックスリスト
        int _searchingId = -1;
        bool _suppressCalculate = true;

        public DropForm()
        {
            InitializeComponent();
            InitControls();
            LoadLootFiles();
        }

        private void InitControls()
        {
            foreach (DataGridViewColumn col in lootDataGridView.Columns)
            {
                col.HeaderCell.Style.WrapMode = DataGridViewTriState.False;
            }
            worldModeComboBox.SelectedIndex = 0;

            skillNotFishToolTip.SetToolTip(notFishLabel, "魚以外のアイテムが釣れる確率を上昇分");
            guaranteedRollToolTip.SetToolTip(guaranteedRollCountTotleLabel, "保証抽選とは通常の抽選とは別の専用テーブルでドロップ率が決まる仕組みです。");
            playerCountLabelToolTip.SetToolTip(playerCountLabel, "プレイヤー人数が増えると1人につき、ボス戦での通常抽選枠数が50%増加します。ボス戦以外の増加はありません。");
            worldModeToolTip.SetToolTip(worldModeLabel, "Hardモードではボス戦での通常抽選枠数を50%増加させます。ボス戦以外の増加はありません。");
            if (Program.IsDeveloper)
            {
                copyTableButton.Visible = true;
                lootIdExplaneLabel.Visible = true;
                lootIdLabel.Visible = true;
            }
        }

        private async void LoadLootFiles()
        {
            List<FileInfo> lootDirectory = _fileManager.LootFilePaths;
            var data = await Task.WhenAll(
                lootDirectory.Select(async fileInfo =>
                {
                    string path = fileInfo.FullName;
                    string fileName = Path.GetFileNameWithoutExtension(fileInfo.Name);
                    LootTable lootTable = await LootTableHelper.LoadFromFileAsync(path);
                    return (fileName, lootTable);
                })
            );
            var orderedData = data.OrderBy(t => t.lootTable.LootTableID).ToArray();
            foreach (var (fileName, lootTable) in orderedData)
            {
                if (LootTableHelper.TableDetails.TryGetValue(fileName, out var details))
                {
                    lootTable.TableAction = details.Action;
                }
            }

            _lootTables = orderedData.Select(d => d.lootTable).ToList();
            lootTableListBox.Items.AddRange(orderedData.Select(d => d.fileName).ToArray());
            if (lootTableListBox.Items.Count > 0)
            {
                // 最初のアイテムを選択状態にする
                lootTableListBox.SelectedIndex = 0;
            }
            _suppressCalculate = false;
            SimurateTrialCounts();
        }

        private void lootTableListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            lootDataGridView.Rows.Clear();
            LootTable table = _lootTables[lootTableListBox.SelectedIndex];
            UpdateModifierVisibility(table.TableAction);
            lootIdLabel.Text = table.LootTableID.ToString();

            // ドロップテーブルの表示
            IEnumerable<LootItem> orderedLootItems = table.Loots
                .OrderByDescending(loot => loot.IsOneOfGuaranteedToDrop)
                .ThenByDescending(loot => loot.RollPerDrop);
            // Lootsの先頭にドロップ無しを移動させる
            if (table.Loots.Any(loot => loot.ObjectID == 0))
            {
                orderedLootItems = orderedLootItems
                    .Where(loot => loot.ObjectID != 0)
                    .Prepend(table.Loots.First(loot => loot.ObjectID == 0));
            }
            foreach (LootItem item in orderedLootItems)
            {
                string displayName = item.ObjectID.ToString();
                if (_fileManager.ItemCatalog.ById.TryGetValue(item.ObjectID, out var catalogItem))
                {
                    displayName = string.IsNullOrEmpty(catalogItem.DisplayString) ? catalogItem.Key : catalogItem.DisplayString;
                }
                lootDataGridView.Rows.Add(item.ObjectID, displayName, item.Amount, item.Weight, item.RollPerDrop * 100f,
                                          item.GuaranteedRollPerDrop * 100f);
            }

            HighlightTargetItemRow(_searchingId);

            // 抽選枠数の表示
            guaranteedRollCountLabel.Text = table.Loots.Exists(item => item.IsOneOfGuaranteedToDrop) ? "1" : "0";
        }

        private void UpdateModifierVisibility(TableAction action)
        {
            bool isBoss = action is TableAction.Boss;
            worldModeLabel.Visible = isBoss;
            worldModeComboBox.Visible = isBoss;
            playerCountLabel.Visible = isBoss;
            playerCountNumericUpDown.Visible = isBoss;

            bool isFishing = action is TableAction.FishingFish or TableAction.FishingLoot;
            notFishLabel.Visible = isFishing;
            increasedChanceToGetFishLoot.Visible = isFishing;
            label13.Visible = isFishing;
            increasedChanceToGetFish.Visible = isFishing;
        }

        /// <summary>
        /// 検索中のアイテムが含まれてる場合、ハイライト表示する
        /// </summary>
        /// <param name="objectId"></param>
        private void HighlightTargetItemRow(int objectId)
        {
            var highLightRow = lootDataGridView.Rows
                .Cast<DataGridViewRow>()
                .FirstOrDefault(row => Convert.ToInt32(row.Cells["objectID"].Value) == objectId);
            if (highLightRow is not null)
            {
                lootDataGridView.ClearSelection();
                highLightRow.Selected = true;
                lootDataGridView.CurrentCell = highLightRow.Cells[0];
                // CellEnterイベントが自動で発生してシミュレートが走る
            }
        }

        private void lootDataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            var colName = lootDataGridView.Columns[e.ColumnIndex];
            switch (colName)
            {
                case { Name: "objectID" }:
                    if ((int)e.Value! == 0)
                    {
                        // ObjectIDが0の場合は空欄にする
                        e.Value = string.Empty;
                    }
                    break;
                case { Name: "ItemName" }:
                    if (e.Value!.ToString() == "None")
                    {
                        // ドロップ無しの表記
                        e.Value = "なし";
                    }
                    break;
                case { Name: "Weight" }:
                    e.Value = ((double)e.Value!).ToString("F4");
                    break;
                case { Name: "RollPerDop" }:
                case { Name: "GuaranteedRoll" }:
                    if ((double)e.Value! == 0)
                    {
                        // 0%の場合は空欄にする
                        e.Value = "----";
                        break;
                    }
                    e.Value = ((double)e.Value!).ToString($"F{decimalPlacesNumericUpDown.Value.ToString()}");
                    break;
                default:
                    break;
            }
        }

        private void lootDataGridView_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            SimurateTrialCounts();
        }

        /// <summary>
        /// DGVのアイテム名をクリックした時にコピーする
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void lootDataGridView_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != ItemName.Index) return;

            if (lootDataGridView.Rows[e.RowIndex].Cells[e.ColumnIndex].FormattedValue is string itemName && itemName.Length > 0)
            {
                Clipboard.SetText(itemName);
            }
        }

        private void worldModeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            SimurateTrialCounts();
        }

        private void playerCountNumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            SimurateTrialCounts();
        }

        private void increasedChanceToGetFishLoot_ValueChanged(object sender, EventArgs e)
        {
            SimurateTrialCounts();
        }

        private void increasedChanceToGetFish_ValueChanged(object sender, EventArgs e)
        {
            SimurateTrialCounts();
        }

        /// <summary>
        /// 複数回シミュレートの期待値計算
        /// </summary>
        private void SimurateTrialCounts()
        {
            if (_suppressCalculate ||
                lootDataGridView.CurrentCell is null ||
                lootTableListBox.SelectedIndex < 0 ||
                _lootTables.Count is 0)
            {
                return;
            }

            LootTable selectedTable = _lootTables[lootTableListBox.SelectedIndex];
            int selectedRowIndex = lootDataGridView.CurrentCell.RowIndex;
            int selectedObjectId = Convert.ToInt32(lootDataGridView.Rows[selectedRowIndex].Cells["objectID"].Value);
            LootItem item = selectedTable.Loots.FirstOrDefault(li => li.ObjectID == selectedObjectId)!;
            double baseRollCountRatio = 1;  //基本抽選枠の枠数倍率
            TableAction tableAction = selectedTable.TableAction;
            DropRange dropRange = selectedTable.UniqueDrops.Copy();

            // Bossテーブルの場合の補正
            if (tableAction is TableAction.Boss)
            {
                // ワールドモードによる補正
                if (worldModeComboBox.SelectedIndex == 1) // HardMode
                    baseRollCountRatio *= 1.5f;

                // プレイヤー人数による補正
                int playerCount = Convert.ToInt32(playerCountNumericUpDown.Value);
                baseRollCountRatio *= 1 + (playerCount - 1) * 0.5f;
                dropRange *= baseRollCountRatio;
            }

            // 正しい抽選枠数の表示
            string correctRollRangeDisplay = dropRange.IsSingleValue ?
                dropRange.Min.ToString() :
                $"{dropRange.Min} - {dropRange.Max}";
            normalRollCountLabel.Text = correctRollRangeDisplay;

            double ratePerLootRoll = dropRange.GetAverage();
            int correctedRollCount = Convert.ToInt32(Math.Round(ratePerLootRoll));
            if (correctedRollCount > 36) correctedRollCount = 36;

            // 釣り確率補正
            double rollperDrop = item.RollPerDrop;
            if (tableAction is TableAction.FishingLoot)
            {
                rollperDrop *= 0.6 + (double)(increasedChanceToGetFishLoot.Value - increasedChanceToGetFish.Value) / 100f;
            }
            else if (tableAction is TableAction.FishingFish)
            {
                rollperDrop *= 0.4 + (double)(increasedChanceToGetFish.Value - increasedChanceToGetFishLoot.Value) / 100f;
            }

            // 保証抽選枠の有無で計算式を変更する
            if (item.IsOneOfGuaranteedToDrop)
            {
                CalculateChancePerRoll = (rollCount) =>
                {
                    // 1回のRollで少なくとも1個取得できる確率
                    double ratePerLoot = 1 - (Math.Pow(1 - rollperDrop, correctedRollCount - 1) * (1 - item.GuaranteedRollPerDrop));
                    // n回のRollで少なくとも1個取得できる確率
                    double ratePerRoll = 1 - Math.Pow(1 - ratePerLoot, rollCount);
                    return ratePerRoll;
                };
            }
            else
            {
                CalculateChancePerRoll = (rollCount) =>
                {
                    // 1回のRollで少なくとも1個取得できる確率
                    double ratePerLoot = 1 - Math.Pow(1 - rollperDrop, correctedRollCount);
                    // n回のRollで少なくとも1個取得できる確率
                    double ratePerRoll = 1 - Math.Pow(1 - ratePerLoot, rollCount);
                    return ratePerRoll;
                };
            }

            int trialCount = 1;
            double ratePerRoll = 0;
            List<(int Count, double Rate)> trialRateCounts = [];
            tryRollsDataGridView.Rows.Clear();
            do
            {
                ratePerRoll = CalculateChancePerRoll(trialCount);
                tryRollsDataGridView.Rows.Add(trialCount, ratePerRoll * 100f);
                trialRateCounts.Add((trialCount, ratePerRoll * 100f));
                trialCount++;
            } while (ratePerRoll < DropUpperLimit && trialCount < 10000);
            expectedCountForDrop25Label.Text = $"{trialRateCounts.FirstOrDefault(t => t.Rate >= 25f).Count}回";
            expectedCountForDrop50Label.Text = $"{trialRateCounts.FirstOrDefault(t => t.Rate >= 50f).Count}回";
            expectedCountForDrop70Label.Text = $"{trialRateCounts.FirstOrDefault(t => t.Rate >= 70f).Count}回";
            expectedCountForDrop90Label.Text = $"{trialRateCounts.FirstOrDefault(t => t.Rate >= 90f).Count}回";
        }

        private void tryRollsDataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            var colName = tryRollsDataGridView.Columns[e.ColumnIndex];
            switch (colName)
            {
                case { Name: "TryCount" }:
                    tryRollsDataGridView.Rows[e.RowIndex].Cells[e.ColumnIndex].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                    break;
                case { Name: "Rate" }:
                    tryRollsDataGridView.Rows[e.RowIndex].Cells[e.ColumnIndex].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                    e.Value = ((double)e.Value!).ToString($"F{decimalPlacesNumericUpDown.Value.ToString()}");
                    break;
                default:
                    break;
            }
        }

        private void decimalPlacesNumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            lootDataGridView.Invalidate();
            tryRollsDataGridView.Invalidate();
        }

        private void lootTableListBox_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            string itemText = (string)lootTableListBox.Items[e.Index];
            string fileName = itemText;

            // 表示名の日本語化
            if (_fileManager.ItemCatalog.ByKey.TryGetValue(itemText, out var catalogItem) && !string.IsNullOrEmpty(catalogItem.DisplayString))
            {
                itemText = catalogItem.DisplayString;
            }
            else if (LootTableHelper.AdditionalTableNameDic.TryGetValue(itemText, out var additionalDisplayName))
            {
                itemText = additionalDisplayName;
            }

            LootTableHelper.TableDetails.TryGetValue(fileName, out var otherLootInfo);

            // 背景色を設定する
            e.DrawBackground();
            if ((e.State & DrawItemState.Selected) == DrawItemState.Selected)
            {
                // 選択中のアイテムの背景色を変更
                e.Graphics.FillRectangle(SystemBrushes.Highlight, e.Bounds);
                e.Graphics.DrawString(itemText, e.Font!, SystemBrushes.HighlightText, e.Bounds);
            }
            else if (_searchResultIndexes.Contains(e.Index))
            {
                // 検索結果のアイテムの背景色を変更
                e.Graphics.FillRectangle(Brushes.Yellow, e.Bounds);
                e.Graphics.DrawString(itemText, e.Font!, SystemBrushes.ControlText, e.Bounds);
            }
            else
            {
                Biome biome = otherLootInfo.Biome;
                Brush brush = LootTableHelper.BiomeColor.TryGetValue(biome, out var biomeColor) ? biomeColor : SystemBrushes.Window;
                e.Graphics.FillRectangle(brush, e.Bounds);
                e.Graphics.DrawString(itemText, e.Font!, SystemBrushes.ControlText, e.Bounds);
            }
            e.DrawFocusRectangle();
        }

        private void dropCalcLinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start(new ProcessStartInfo("https://github.com/KujoYuki/CoreKeeperCharaDataEditor/blob/main/Document/dropItems.md") { UseShellExecute = true });
        }

        /// <summary>
        /// wiki編集用にドロップテーブルをコピー
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void copyTableButton_Click(object sender, EventArgs e)
        {
            LootTable table = _lootTables[lootTableListBox.SelectedIndex];
            table.Loots = table.Loots.OrderByDescending(loot => loot.IsOneOfGuaranteedToDrop)
                .ThenByDescending(loot => loot.GuaranteedRollPerDrop)
                .ThenByDescending(loot => loot.RollPerDrop).ToList();
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"抽選回数 {table.UniqueDrops}");
            string hasGuaranteed = table.Loots.Exists(item => item.IsOneOfGuaranteedToDrop) ? "あり" : "なし";
            sb.AppendLine($"保証抽選 {hasGuaranteed}");
            sb.AppendLine("|>|~アイテム|~通常抽選確率[%]|~保証抽選確率[%]|h");
            foreach (var item in table.Loots)
            {
                string itemName = item.ObjectID.ToString();
                string itemNameWithoutCount = itemName;
                if (_fileManager.ItemCatalog.ById.TryGetValue(item.ObjectID, out var catalogItem) && !string.IsNullOrEmpty(catalogItem.DisplayString))
                {
                    itemName = itemNameWithoutCount = catalogItem.DisplayString;
                }
                if (itemName == "0")
                {
                    itemName = "なし";
                }
                if (item.Amount.Max != 1)
                {
                    itemName += $" x{item.Amount}";
                }
                string normalRate = (item.RollPerDrop * 100f).ToString($"F{decimalPlacesNumericUpDown.Value.ToString()}");
                string guaranteedRate = item.IsOneOfGuaranteedToDrop ? (item.GuaranteedRollPerDrop * 100f).ToString($"F{decimalPlacesNumericUpDown.Value.ToString()}") : "----";
                string imagePath = itemName == "なし" ? string.Empty : $"&ref(画像保管場所/{itemNameWithoutCount}.png,nolink,36x36);";
                sb.AppendLine($"| {imagePath} | {itemName} | {normalRate} | {guaranteedRate} |");
            }
            sb.AppendLine($"(ver {AboutBox.GameVersion})");
            Clipboard.SetText(sb.ToString());
        }

        /// <summary>
        /// objectIDでの検索ダイアログを出す
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void searchButton_Click(object sender, EventArgs e)
        {
            if (_searchForm is not null && !_searchForm.IsDisposed)
            {
                if (_searchForm.WindowState == FormWindowState.Minimized)
                {
                    _searchForm.WindowState = FormWindowState.Normal;
                }

                _searchForm.Activate();
                return;
            }

            _searchForm = new SearchForm(HighlightTable);
            _searchForm.FormClosed += SearchForm_FormClosed;
            _searchForm.Text += "(ドロップ率計算)";
            _searchForm.Show(this);
        }

        /// <summary>
        /// 検索から選択したobjectIDが含まれるテーブルをハイライトする処理
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void HighlightTable(int objectId)
        {
            _searchResultIndexes.Clear();

            // 検索IDを持つドロップテーブルをハイライトする
            for (int i = 0; i < _lootTables.Count; i++)
            {
                LootTable table = _lootTables[i];
                if (table.Loots.Any(loot => loot.ObjectID == objectId))
                {
                    _searchResultIndexes.Add(i);
                }
            }
            if (_searchResultIndexes.Count > 0)
            {
                // 最初の検索結果を選択状態にする
                _searchingId = objectId;
                lootTableListBox.SelectedIndex = _searchResultIndexes.FirstOrDefault();
                HighlightTargetItemRow(_searchingId);
            }
            lootTableListBox.Invalidate();
        }

        private void SearchForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            // 検索結果を初期化して、ドロップテーブルのハイライトを解除する
            _searchForm = null;
            _searchingId = -1;
            _searchResultIndexes.Clear();
            lootTableListBox.Invalidate();
        }
    }
}
