using CKCharaDataEditor.Forms;
using CKCharaDataEditor.Models;
using CKCharaDataEditor.Models.Food;
using CKCharaDataEditor.Models.ItemAux;
using CKCharaDataEditor.Models.Items;
using CKCharaDataEditor.Resources;
using System.Runtime.Versioning;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Globalization;

namespace CKCharaDataEditor
{
    /// <summary>
    /// 単一のセーブデータに対する読み書きモジュール
    /// </summary>
    [SupportedOSPlatform("windows")]
    public sealed class SaveDataManager
    {
        private static SaveDataManager? _instance;
        public static SaveDataManager Instance => _instance ??= new();
        private Item? _copiedItem;
        private Item[]? _copiedInventory;
        private string _saveDataPath = string.Empty;
        public string SaveDataPath
        {
            get => _saveDataPath;
            set
            {
                if (Path.Exists(value))
                {
                    _saveDataPath = value;
                    _saveData = LoadInventory(out var items);
                    Items = items;
                }
            }
        }

        private string _installFolderPath = string.Empty;
        public string InstallFolderPath
        {
            get => _installFolderPath;
            set
            {
                _installFolderPath = value;
            }
        }

        public List<Item> Items { get; private set; } = [];
        private JsonObject _saveData = [];

        private SaveDataManager()
        {
            // Singleton pattern
        }

        public static string SanitizeJsonString(string origin)
        {
            return origin.Replace("Infinity", "\"Infinity\"");
        }

        public static string RestoreJsonString(string processed)
        {
            return processed.Replace("\"Infinity\"", "Infinity");
        }

        private JsonObject LoadInventory(out List<Item> items)
        {
            try
            {
                string saveDataContents = File.ReadAllText(SaveDataPath);
                // conditionsList中のInfinity文字列により例外が出るのを回避する
                saveDataContents = SanitizeJsonString(saveDataContents);

                _saveData = JsonNode.Parse(saveDataContents)!.AsObject();

                var inventoryBase = _saveData["inventory"]!.AsArray();
                var inventoryName = _saveData["inventoryObjectNames"]!.AsArray();
                var inventoryAuxData = _saveData["inventoryAuxData"]!.AsArray();

                if (GetCharacterDataVersion() < 11)
                {
                    var limitedItems = inventoryBase
                    .Zip(inventoryName, inventoryAuxData)
                    .Select(x => (item: x.First!, objectName: x.Second!, auxData: x.Third!));

                    items = [];
                    foreach (var (item, objectName, auxData) in limitedItems)
                    {
                        int objectID = item["objectID"]!.GetValue<int>();
                        int amount = item["amount"]!.GetValue<int>();
                        int variation = item["variation"]!.GetValue<int>();
                        int variationUpdateCount = item["variationUpdateCount"]!.GetValue<int>();
                        string objectInternalName = objectName!.GetValue<string>()!;
                        var itemAux = new ItemAuxData(auxData["index"]!.GetValue<int>(), auxData["data"]!.GetValue<string>());
                        items.Add(new(objectID, amount, variation, variationUpdateCount, objectInternalName, itemAux));
                    }
                    return _saveData;
                }
                else
                {
                    // インベントリのロック機能が実装後のデータでは、ロックを含めて描きこむ必要がある
                    var inventoryLocked = _saveData["lockedObjects"]!.AsArray();

                    var limitedItems = inventoryBase
                    .Zip(inventoryName, inventoryAuxData)
                    .Zip(inventoryLocked)
                    .Select(x => (item: x.First.First!, keyName: x.First.Second!, auxData: x.First.Third!, locked: x.Second!));

                    items = [];
                    foreach (var (item, keyName, auxData, locked) in limitedItems)
                    {
                        int objectID = item["objectID"]!.GetValue<int>();
                        int amount = item["amount"]!.GetValue<int>();
                        int variation = item["variation"]!.GetValue<int>();
                        int variationUpdateCount = item["variationUpdateCount"]!.GetValue<int>();
                        string objectInternalName = keyName!.GetValue<string>()!;
                        var itemAux = new ItemAuxData(auxData["index"]!.GetValue<int>(), auxData["data"]!.GetValue<string>());
                        bool objectLocked = locked!.GetValue<bool>()!;
                        items.Add(new(objectID, amount, variation, variationUpdateCount, objectInternalName, itemAux, objectLocked));
                    }
                    return _saveData;
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("セーブデータの読み込みに失敗しました。", ex);
            }
        }

        public ItemAuxData GetAuxData(int insertIndex)
        {
            var auxData = _saveData["inventoryAuxData"]![insertIndex]!;
            return new ItemAuxData(auxData["index"]!.GetValue<int>(), auxData["data"]!.GetValue<string>());
        }

        /// <summary>
        /// アイテムのデータを書き込みます。
        /// </summary>
        /// <param name="insertIndex">インベントリ内の上書き位置</param>
        /// <param name="item">新しいアイテム</param>
        /// <returns></returns>
        public bool WriteItemData(int insertIndex, Item item)
        {
            ItemInfo itemBase = new(item.objectID, item.amount, item.variation, item.variationUpdateCount);
            try
            {
                _saveData["inventory"]![insertIndex] = JsonNode.Parse(JsonSerializer.Serialize(itemBase, StaticResource.SerializerOption));
                _saveData["inventoryObjectNames"]![insertIndex] = item.keyName;
                _saveData["inventoryAuxData"]![insertIndex] = JsonNode.Parse(JsonSerializer.Serialize(item.Aux, StaticResource.SerializerOption));
                
                if (!_saveData.TryGetPropertyValue("lockedObjects", out JsonNode? lockedObjectsNode) || lockedObjectsNode is null)
                {
                    lockedObjectsNode![insertIndex] = item.Locked;
                    _saveData["lockedObjects"] = lockedObjectsNode;
                }

                if (GetLastActiveSessionId() != Guid.Empty)
                {
                    ResetLastActiveSession();
                }

                string changedJson = JsonSerializer.Serialize(_saveData, StaticResource.SerializerOption);

                // 書き込む前に元jsonの構文に戻す
                changedJson = RestoreJsonString(changedJson);

                File.WriteAllText(SaveDataPath, changedJson);
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// 最終接続セッションIDをGuid.Emptyにリセットします。
        /// ログイン時のゲーム側処理によってインベントリのロールバックが発生しないようにします。
        /// </summary>
        private void ResetLastActiveSession()
        {
            if (!_saveData.TryGetPropertyValue("lastActiveSession", out var lastActiveSessionNode) || lastActiveSessionNode is null)
            {
                // バージョンが古いキャラデータはキー自体が存在しないため、何もしない
                return;
            }

            JsonObject valueObj = lastActiveSessionNode["Value"]!.AsObject();
            valueObj["x"] = 0;
            valueObj["y"] = 0;
            valueObj["z"] = 0;
            valueObj["w"] = 0;
            _saveData["lastActiveSession"]!["Value"] = valueObj;
        }

        public void RewriteAllItemData()
        {
            _saveData["inventory"] = JsonNode.Parse(JsonSerializer.Serialize(Items.Select(i => i), StaticResource.SerializerOption));
            _saveData["inventoryObjectNames"] = JsonNode.Parse(JsonSerializer.Serialize(Items.Select(i => i.keyName), StaticResource.SerializerOption));
            _saveData["inventoryAuxData"] = JsonNode.Parse(JsonSerializer.Serialize(Items.Select(i => i.Aux), StaticResource.SerializerOption));
            //IncrementLastActiveSessionWorldId();    // 1.2.0.7より最終接続サーバーIDの更新は切断のチェックと切り離されたため、ここでは呼び出さない
            string changedJson = JsonSerializer.Serialize(_saveData, StaticResource.SerializerOption);
            changedJson = RestoreJsonString(changedJson);
            File.WriteAllText(SaveDataPath, changedJson);
        }

        public bool IsClearData()
        {
            return _saveData["hasUnlockedSouls"]?.GetValue<bool>() is true
                   && _saveData["collectedSouls"]?.AsArray().Count is 6
                   && _saveData["hasPlayedOutro"]?.GetValue<bool>() is true;
        }

        public bool IsCreativeData()
        {
            string charaSlotString = Path.GetFileNameWithoutExtension(SaveDataPath);
            if (int.TryParse(charaSlotString, out int charaSlotNo))
            {
                if (charaSlotNo >= 30)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// IncreasedMaxHealthPermanentの増分検知
        /// </summary>
        /// <param name="increasedHealth"></param>
        /// <returns></returns>
        public bool HasOveredHealth(out int increasedHealth)
        {
            int? increasedHealthNullable = _saveData["conditionsList"]?.AsArray()
                .Select(x => JsonSerializer.Deserialize<Condition>(x, StaticResource.SerializerOption))
                .Where(c => ConditionForm.IncreaseHealthMax.Contains(c!.Id))
                .Sum(c => c!.Value);
            if (increasedHealthNullable is null)
            {
                increasedHealth = 0;
                return false;
            }
            increasedHealth = increasedHealthNullable.Value;
            if (increasedHealth < 2000) return false;

            return true;
        }

        public void CalculateRecipeCounts(out int userCreateRecipeCount, out List<Recipe> exceptRecipe)
        {
            int[] allFoodID = RecipeHelper.AllIngredients.Select(c => c.objectID).ToArray();

            List<Recipe> discoveredUserRecipe = _saveData["discoveredObjects2"]!.AsArray()
                .Select(obj => JsonSerializer.Deserialize<DiscoveredObjects>(obj)!)
                .Where(o => RecipeHelper.CookedFoodAllIds.Contains(o.objectID))   // 料理アイテムに絞り込み
                .Where(o => o.variation > 0 && (uint)o.variation <= uint.MaxValue)   // variationが0か32bitで表現できない場合は除外。（非正規料理はこの範囲になることがある）
                .Select(dicoverdObj => new Recipe(dicoverdObj))
                //.Distinct() //hack 重複排除は不要？テスト時に不具合があれば戻す
                .ToList();

            userCreateRecipeCount = RecipeHelper.AllRecipes
                .Intersect(discoveredUserRecipe, new RecipeComparer())  // 等価比較を明示的指定
                .Count();
            exceptRecipe = RecipeHelper.AllRecipes
                .Except(discoveredUserRecipe, new RecipeComparer())
                .ToList();    //未作成のレシピ
        }

        public void ListUncreatedRecipes()
        {
            CalculateRecipeCounts(out int userRecipeCount, out var exceptRecipes);
            double cookRate = (double)userRecipeCount / RecipeHelper.AllRecipes.Count;

            DialogResult outputResult = MessageBox.Show($"現在のレシピ網羅率は {cookRate:P2} %です。" +
                $"（{userRecipeCount} / {RecipeHelper.AllRecipes.Count}）\n\n" +
                $"未取得のレシピを出力しますか？", "", MessageBoxButtons.YesNo);
            if (outputResult is DialogResult.Yes && exceptRecipes.Count > 0)
            {
                var foodBuilder = new StringBuilder();
                foreach (Recipe recipe in exceptRecipes)
                {
                    string primaryIngredientDisplayName = RecipeHelper.AllIngredientsWithObsolute.Single(i => i.objectID == recipe.PrimaryIngredient).DisplayName;
                    string secondaryIngredientDisplayName = RecipeHelper.AllIngredientsWithObsolute.Single(i => i.objectID == recipe.SecondaryIngredient).DisplayName;
                    foodBuilder.AppendLine($"{primaryIngredientDisplayName} + {secondaryIngredientDisplayName}");
                }

                using SaveFileDialog saveFileDialog = new();
                saveFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
                saveFileDialog.DefaultExt = "txt";
                saveFileDialog.AddExtension = true;
                saveFileDialog.FileName = "UncreatedRecipe.txt";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string path = saveFileDialog.FileName;
                    File.WriteAllText(path, foodBuilder.ToString());
                    MessageBox.Show($"{exceptRecipes.Count} 通りのレシピを出力しました。");
                }
            }
        }

        public void DeleteAllRecipes()
        {
            List<DiscoveredObjects> discoveredObjectWithoutRecipe = _saveData["discoveredObjects2"]!.AsArray()
                .Select(obj => JsonSerializer.Deserialize<DiscoveredObjects>(obj)!)
                .Where(obj => !RecipeHelper.CookedFoodAllIds.Contains(obj.objectID))
                .ToList();
            _saveData["discoveredObjects2"] = JsonNode.Parse(JsonSerializer.Serialize(discoveredObjectWithoutRecipe, StaticResource.SerializerOption));
            // データ書き込み
            string changedJson = JsonSerializer.Serialize(_saveData, StaticResource.SerializerOption);
            changedJson = RestoreJsonString(changedJson);
            File.WriteAllText(SaveDataPath, changedJson);
        }

        /// <summary>
        /// 全てのレシピを発見済みにする
        /// </summary>
        internal void AddAllRecipes()
        {
            List<DiscoveredObjects> allRecipe = RecipeHelper.AllRecipes
                .Select(r =>
                {
                    // 高レアリティ版も追加する
                    Recipe higherRarityRecipe = r.Rarity switch
                    {
                        CookRarity.Common => r with { Rarity = CookRarity.Rare },
                        CookRarity.Rare => r with { Rarity = CookRarity.Epic },
                        _ => throw new ArgumentException("RecipeHelper.AllRecipes was strange."),
                    };
                    return new Recipe[] { r, higherRarityRecipe };
                })
                .SelectMany(recipes => recipes.Select(recipe => recipe.ToDiscoveredObjects()))
                .ToList();
            List<DiscoveredObjects> discoveredObjectWithAllRecipe = _saveData["discoveredObjects2"]!.AsArray()
                .Select(obj => JsonSerializer.Deserialize<DiscoveredObjects>(obj)!)
                .Where(obj => !RecipeHelper.CookedFoodAllIds.Contains(obj.objectID))    // 既にあるレシピを全て除外し
                .Concat(allRecipe)                                                      // 全レシピを追加する
                .ToList();

            _saveData["discoveredObjects2"] = JsonNode.Parse(JsonSerializer.Serialize(discoveredObjectWithAllRecipe, StaticResource.SerializerOption));
            // データ書き込み
            string changedJson = JsonSerializer.Serialize(_saveData, StaticResource.SerializerOption);
            changedJson = RestoreJsonString(changedJson);
            File.WriteAllText(SaveDataPath, changedJson);
        }

        internal int DeleteAbnormalRecipes()
        {
            List<DiscoveredObjects> allRecipe = RecipeHelper.AllRecipes
                .Select(r =>
                {
                    // 高レアリティ版も追加する
                    Recipe higherRarityRecipe = r.Rarity switch
                    {
                        CookRarity.Common => r with { Rarity = CookRarity.Rare },
                        CookRarity.Rare => r with { Rarity = CookRarity.Epic },
                        _ => throw new ArgumentException("RecipeHelper.AllRecipes was strange."),
                    };
                    return new Recipe[] { r, higherRarityRecipe };
                })
                .SelectMany(recipes => recipes.Select(recipe => recipe.ToDiscoveredObjects()))
                .ToList();
            List<DiscoveredObjects> abnormalRecipes = _saveData["discoveredObjects2"]!.AsArray()
                .Select(obj => JsonSerializer.Deserialize<DiscoveredObjects>(obj)!)
                .Where(obj => RecipeHelper.CookedFoodAllIds.Contains(obj.objectID))    // レシピを全て抽出し
                .Where(discoveredRecipe => !allRecipe.Contains(discoveredRecipe))   // 全レシピにもない、つまり異常なレシピを除外する
                .ToList();

            List<DiscoveredObjects> withoutAbnormalRecipes = _saveData["discoveredObjects2"]!.AsArray()
                .Select(obj => JsonSerializer.Deserialize<DiscoveredObjects>(obj)!)
                .Where(obj => !abnormalRecipes.Any(r => r.objectID == obj.objectID && r.variation == obj.variation))
                .ToList();

            _saveData["discoveredObjects2"] = JsonNode.Parse(JsonSerializer.Serialize(withoutAbnormalRecipes, StaticResource.SerializerOption));
            // データ書き込み
            string changedJson = JsonSerializer.Serialize(_saveData, StaticResource.SerializerOption);
            changedJson = RestoreJsonString(changedJson);
            File.WriteAllText(SaveDataPath, changedJson);

            return abnormalRecipes.Count;
        }

        public List<Condition> GetConditions()
        {
            List<Condition> conditions = _saveData["conditionsList"]?.AsArray()
                .Select(c => JsonSerializer.Deserialize<Condition>(c, StaticResource.SerializerOption)!)
                .ToList()!;
            return conditions;
        }

        public static void BackUpConditions(IEnumerable<Condition> conditions, string filePath)
        {
            conditions = conditions.OrderBy(c => c.Id);
            // 必要あらば例外処理

            JsonNode? conditionsNode = JsonNode.Parse(JsonSerializer.Serialize(conditions, StaticResource.SerializerOption));
            string changedJson = JsonSerializer.Serialize(conditionsNode, StaticResource.SerializerOption);
            changedJson = RestoreJsonString(changedJson);
            File.WriteAllText(filePath, changedJson);
        }

        /// <summary>
        /// Conditionsのみを記述したバックアップファイルを読み込む
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public static List<Condition> LoadConditions(string filePath)
        {
            string jsonString = SanitizeJsonString(File.ReadAllText(filePath));
            List<Condition>? conditions = JsonSerializer.Deserialize<List<Condition>>(jsonString, StaticResource.SerializerOption)?
                .OrderBy(c => c.Id)
                .ToList();
            return conditions ??= [];
        }

        public void OverrideConditions(IEnumerable<Condition> conditions)
        {
            _saveData["conditionsList"] = JsonNode.Parse(JsonSerializer.Serialize(conditions, StaticResource.SerializerOption));
            string changedJson = JsonSerializer.Serialize(_saveData, StaticResource.SerializerOption);
            changedJson = RestoreJsonString(changedJson);
#if DEBUG
            // デバッグ時はdebug.jsonへ結果を保存する
            _saveDataPath = Path.Combine(Path.GetDirectoryName(SaveDataPath)!, "debug.json");
#endif
			File.WriteAllText(SaveDataPath, changedJson);
        }

        public void TsetseWell()
        {
            var conditions = GetConditions();
            if (conditions.Any(c => c.Id == 16))
            {
                conditions.RemoveAt(conditions.FindIndex(c => c.Id == 16));
            }
            _saveData["conditionsList"] = JsonNode.Parse(JsonSerializer.Serialize(conditions, StaticResource.SerializerOption));
            string changedJson = JsonSerializer.Serialize(_saveData, StaticResource.SerializerOption);
            changedJson = RestoreJsonString(changedJson);
            File.WriteAllText(SaveDataPath, changedJson);
        }

        internal Item CopyItem(int index)
        {
            _copiedItem = Items[index];
            return _copiedItem;
        }

        internal Item PasteItem()
        {
            return _copiedItem ?? Item.Default;
        }

        internal void CopyInventory()
        {
            _copiedInventory = Items.ToArray();
        }

        internal void PasteInventory()
        {
            if (_copiedInventory is not null)
            {
                Items = _copiedInventory.ToList();
                RewriteAllItemData();
            }
        }

        internal bool HasCopiedInventory()
        {
            return _copiedInventory is not null;
        }

        internal List<Skill> LoadSkillPoint()
        {
            return _saveData["skills"]!.AsArray()
                .Select(s => JsonSerializer.Deserialize<Skill>(s, StaticResource.SerializerOption)!)
                .OrderBy(s => s.skillID)
                .ToList();
        }

        internal void WriteSkillPoint(IEnumerable<Skill> skills)
        {
            _saveData["skills"] = JsonNode.Parse(JsonSerializer.Serialize(skills, StaticResource.SerializerOption));

            string changedJson = JsonSerializer.Serialize(_saveData, StaticResource.SerializerOption);
            changedJson = RestoreJsonString(changedJson);
            File.WriteAllText(SaveDataPath, changedJson);
        }

        internal string GetCharacterName()
        {
            var byteNameList = new List<byte>();
            string nameKey = (GetCharacterDataVersion() >= 14)? "characterCustomizationNew" : "characterCustomization";
            JsonObject byteName = _saveData[nameKey]!["name"]!["bytes"]!["offset0000"]!.AsObject();
            JsonObject additionalName = _saveData[nameKey]!["name"]!["bytes"]!.AsObject();
            
            foreach (var byteEntry in byteName.Concat(additionalName))
            {
                // 値を取得し、バイトデータに変換
                if (byteEntry.Value is JsonValue byteValue && byteValue.TryGetValue<byte>(out byte byteData))
                {
                    byteNameList.Add(byteData);
                }
            }

            string characterName = Encoding.UTF8.GetString(byteNameList.ToArray());
            return characterName;
        }

        internal int GetCharacterDataVersion()
        {
            var version = _saveData["version"]!.GetValue<int>();
            return version;
        }

        /// <summary>
        /// キャラデータフォーマットに大きな変更があった場合に、応急処置として使う。
        /// </summary>
        /// <param name="version"></param>
        internal void SetCharacterDataVersion(int version)
        {
            _saveData["version"] = version;
            string changedJson = JsonSerializer.Serialize(_saveData, StaticResource.SerializerOption);
            changedJson = RestoreJsonString(changedJson);
            File.WriteAllText(SaveDataPath, changedJson);
        }

        internal IEnumerable<Guid> GetJoinedMapIds()
        {
            var mapGuids = _saveData["servers"]!.AsArray()
                .Select(guidObj => new Guid(guidObj!.AsObject()["serverGuid"]!.ToString()));
            return mapGuids;
        }

        internal void DeleteMapId(Guid targetMapId)
        {
            var joinedServersArray = _saveData["servers"]!.AsArray();
            var filteredServers = joinedServersArray
                .Where(mapIds => mapIds!.AsObject()["serverGuid"]!.ToString() != targetMapId.ToString().Replace("-", ""))
                .ToList();
            _saveData["servers"] = JsonNode.Parse(JsonSerializer.Serialize(filteredServers, StaticResource.SerializerOption));
            string changedJson = JsonSerializer.Serialize(_saveData, StaticResource.SerializerOption);
            changedJson = RestoreJsonString(changedJson);
            File.WriteAllText(SaveDataPath, changedJson);
        }

        internal Guid GetLastActiveSessionId()
        {
            if (!_saveData.TryGetPropertyValue("lastActiveSession", out var lastActiveSessionNode) || lastActiveSessionNode is null)
            {
                // バージョンが12以前の古いキャラデータはキー自体が存在しないため、Guid.Emptyを返す
                return Guid.Empty;
            }

            var changedOrderWorldId = lastActiveSessionNode["Value"]!.AsObject()
                .Select(fourbyte =>
                {
                    uint values = uint.Parse(fourbyte.Value!.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture);
                    return BitConverter.GetBytes(values).ToArray();
                })
                .SelectMany(bytes => bytes)
                .Select(bytes =>
                {
                    byte upper = (byte)((bytes & 0xF0) >> 4);
                    byte lower = (byte)((bytes & 0x0F) << 4);
                    return (byte)(upper | lower);
                })
                .ToArray();

            byte[] originalId = RestoreByteOrder(changedOrderWorldId);
            return new Guid(originalId);
        }

        private static byte[] RestoreByteOrder(byte[] changedbytes)
        {
            byte[] originalId = new byte[16];
            int[] map =
            [
                3, 2, 1, 0,    // reverse first 4 bytes
                5, 4,          // reverse next 2 bytes
                7, 6,          // reverse next 2 bytes
                8, 9, 10, 11, 12, 13, 14, 15 // keep as is
            ];
            for (int i = 0; i < map.Length; i++)
            {
                originalId[i] = changedbytes[map[i]];
            }
            return originalId;
        }

        /// <summary>
        /// インベントリ先頭の装備アイテム4つを、アイテムLvごとに20個ずつ複製します。
        /// </summary>
        internal void DupeEquipmentEachLv()
        {
            Item[] items = Items.Take(4).ToArray();

            // 通常のアイテム枠とポーチのアイテム枠
            Queue<int> itemSlot = new(
                Enumerable.Range(0, 50)
                    .Concat(Enumerable.Range(87, 10))
                    .Concat(Enumerable.Range(98, 10))
                    .Concat(Enumerable.Range(109, 10))
                    .Concat(Enumerable.Range(120, 10))
                    );
            foreach (var item in items)
            {
                for (int i = 0; i < 21; i++)
                {
                    Item newItem = item with
                    {
                        variation = i
                    };
                    WriteItemData(itemSlot.Dequeue(), newItem);
                }
            }
        }

        public void ListupUnobtainedItem()
        {
            if (!FileManager.Instance.ItemCatalog.Items.Any(item => !string.IsNullOrEmpty(item.DisplayString)))
            {
                MessageBox.Show("言語リソースのパスが設定されていません。\n処理を中断します", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            StringBuilder outputText = new("objectID\tアイテム名\n");

            List<int> discoveredEquipIds = _saveData["discoveredObjects2"]!.AsArray()
                .Select(obj => JsonSerializer.Deserialize<DiscoveredObjects>(obj)!)
                .Select(obj => obj.objectID)
                .Distinct()
                .Order()
                .ToList();
            List<int> allEquip = FileManager.Instance.ItemCatalog.Items
                .Where(item => !string.IsNullOrEmpty(item.DisplayString))
                .Select(item => item.Id)
                .Order()
                .ToList();
            var unobtainedEquipIds = allEquip.Except(discoveredEquipIds)
                .Where(objectID => (objectID > 3000 && objectID >= 3400) || (objectID >= 3550 && objectID < 3600)) // 敵モブアイテムを除外
                .Select(objectID =>
                {
                    string displayName = FileManager.Instance.ItemCatalog.ById[objectID].DisplayString;
                    outputText.AppendLine($"{objectID}\t{displayName}");
                    return (objectID: objectID, displayName: displayName);
                })
                .ToList();

            using SaveFileDialog saveFileDialog = new();
            saveFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            saveFileDialog.DefaultExt = "txt";
            saveFileDialog.AddExtension = true;
            saveFileDialog.FileName = "UnobtainedItem.txt";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                string path = saveFileDialog.FileName;
                File.WriteAllText(path, outputText.ToString());
                MessageBox.Show($"{unobtainedEquipIds.Count} の未発見アイテムを出力しました。");
            }
        }

        /// <summary>
        /// インベントリ内の有効なアイテムのamaountを全て8000個に変更します。
        /// </summary>
        public void DupeInventory()
        {
            List<int> itemSlotNo = new(
                Enumerable.Range(0, 50)
                    .Concat(Enumerable.Range(87, 10))
                    .Concat(Enumerable.Range(98, 10))
                    .Concat(Enumerable.Range(109, 10))
                    .Concat(Enumerable.Range(120, 10)));
            foreach (int slotNo in itemSlotNo)
            {
                if (Items[slotNo].amount == 0)  continue;
                Item yachi8000 = Items[slotNo] with {amount = 8000};
                WriteItemData(slotNo, yachi8000);
            }
        }

        internal string ReadCharaType()
        {
            if (_saveData.TryGetPropertyValue("characterType", out var type))
            {
                return type!.GetValue<int>().ToString();
            }
            else
            {
                return "1"; // デフォルト難易度は1（ノーマル）
            }
        }

        internal void WriteCharaType(int charcterType)
        {
            _saveData["characterType"] = charcterType;

            string changedJson = JsonSerializer.Serialize(_saveData, StaticResource.SerializerOption);
            // 書き込む前に元jsonの構文に戻す
            changedJson = RestoreJsonString(changedJson);

            File.WriteAllText(SaveDataPath, changedJson);
        }
    }
}
