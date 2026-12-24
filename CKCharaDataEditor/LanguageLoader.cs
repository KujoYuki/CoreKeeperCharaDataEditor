using CKCharaDataEditor.Models.Items;
using System.Diagnostics;
using System.Text;

namespace CKCharaDataEditor
{
	public static class LanguageLoader
	{
		/// <summary>
		/// 動作確認用に単体でリソースを合成し、tsvファイルにします。
		/// </summary>
		/// <param name="args"></param>
		public static void OutputVisibleResource(string installPath, string outputFolderPath)
		{
			var catalog = CreateItemCatalog(installPath);
			List<string> outputNumericLines = catalog.Items
				.Where(item => !string.IsNullOrEmpty(item.DisplayString))
				.Select(item => $"{item.Id}\t{item.Key}\t{item.DisplayString}").ToList();
			// 新規TSVファイルに出力
			string langResourceFilePath = Path.Combine(outputFolderPath, "allItemList.tsv");
#if DEBUG
			OutPutFixedLineFeedResource(installPath, outputFolderPath); // 改行コードの混入を修正したリソースを出力
            OutputTextlessResource(installPath, outputFolderPath); // 翻訳が空のリソースを出力
#endif
            File.WriteAllLines(langResourceFilePath, outputNumericLines, Encoding.UTF8);
			OutPutJapaneseResource(installPath, outputFolderPath);		// 全ての言語リソースの日英を抽出。
			Debug.WriteLine($"TSVファイルが出力されました: {outputFolderPath}");
		}

        /// <summary>
        /// Ressourcesに同梱するための修正済みリソースを出力します。
        /// </summary>
        /// <param name="installPath"></param>
        /// <param name="outputFolderPath"></param>
        public static void OutPutFixedLineFeedResource(string installPath, string outputFolderPath)
        {
            string localizationPath = Path.Combine(installPath, @"localization\Localization.csv");
            if (!File.Exists(localizationPath)) return;
            List<string[]> languageResourceTwo = File.ReadAllLines(localizationPath)
                .Select(line => line.Split('\t'))
                .ToList();
			List<string> trancelation = FixLineFeed(languageResourceTwo, languageResourceTwo.First().Length)
				.Where(words => IsNecessaryKey(words[0]))
				.Select(words => string.Join("\t", words))
				.ToList();
            string outputPath = Path.Combine(outputFolderPath, "FixedLineFeedLocalization.tsv");
            File.WriteAllLines(outputPath, trancelation, Encoding.UTF8);
            Debug.WriteLine($"改行修正したTSVファイルが出力されました: {outputPath}");
        }

		public static bool IsNecessaryKey(string key)
		{
			// 不要なキーの条件を定義する、主にmod由来
			if (key.StartsWith("ItemBrowser")
				|| key.StartsWith("BuildingBlueprint")
				|| key.Contains("CoreLib")
                || key.Contains("PlacementPlus"))
			{
				return false;
			}
			return true;
		}

		/// <summary>
		/// ローカライズ データに存在しない ObjectID とキーの組み合わせを抽出し、TSV ファイルとして出力します。
		/// </summary>
		/// <remarks>出力ファイルは UTF-8 で保存され、各行は ObjectID とキーをタブ区切りで含みます。</remarks>
		/// <param name="installPath">ローカライズ情報と ObjectID 対応情報の読み込み元となるインストール パス。</param>
		/// <param name="outputFolderPath">TextlessResources.tsv の出力先フォルダー パス。</param>
        private static void OutputTextlessResource(string installPath, string outputFolderPath)
        {
			var catalog = CreateItemCatalog(installPath);
			List<string> textlessResources = catalog.Items
				.Where(item => string.IsNullOrEmpty(item.DisplayString))
				.Where(item => !item.Key.EndsWith("Projectile"))
				.Select(item => $"{item.Id}\t{item.Key}")
				.ToList();
            string outputPath = Path.Combine(outputFolderPath, "TextlessResources.tsv");
            File.WriteAllLines(outputPath, textlessResources, Encoding.UTF8);
			Debug.WriteLine($"翻訳テキストのないObjectID一覧が出力されました: {outputPath}");
        }

		/// <summary>
		/// ObjectID と日本語のリソースから全件のカタログを生成します。
		/// </summary>
		public static ItemCatalogCollection CreateItemCatalog(string installPath)
		{
			string originObjectIdPath = Path.Combine(installPath, @"CoreKeeper_Data\StreamingAssets\Conf\ID\ObjectID.json");
			string bundledObjectIdPath = Path.Combine(Directory.GetCurrentDirectory(), "Resources", "ObjectID.json");
			string originLocalizationPath = Path.Combine(installPath, @"localization\Localization.csv");
			string bundledLocalizationPath = Path.Combine(Directory.GetCurrentDirectory(), "Resources", "Localization.csv");

			string objectIdPath = File.Exists(originObjectIdPath) ? originObjectIdPath : bundledObjectIdPath;
			string localizationPath = File.Exists(originLocalizationPath) ? originLocalizationPath : bundledLocalizationPath;

			Dictionary<string, int> objectIds = File.ReadAllLines(objectIdPath)
				.Select(line => line.Trim().TrimEnd(','))
				.Where(line => line.Length > 0 && line != "{" && line != "}")
				.Select(line => line.Split(':', 2))
				.ToDictionary(parts => parts[0].Trim().Trim('"'), parts => int.Parse(parts[1].Trim()));

			List<string[]> resources = File.ReadAllLines(localizationPath)
				.Select(line => line.Split('\t')).ToList();
			string[] header = resources.First();
			int japaneseColumnIndex = Array.IndexOf(header, "Japanese");
			if (japaneseColumnIndex < 0)
				throw new InvalidDataException($"Japanese column not found in {localizationPath}");

			Dictionary<int, string> translations = new();
			foreach (string[] words in FixLineFeed(resources, header.Length).Skip(1))
			{
				if (words.Length < header.Length || words[0].EndsWith("Desc") ||
                    !(words[0].StartsWith("Items/") /*|| words[0].StartsWith("PetTalents/") || words[0].StartsWith("Conditions/")*/))
					// hack　冗長な翻訳取得処理が多いので、元の翻訳取得から、アイテム用と、それい以外を同時に作るようにする
                    continue;
				string key = words[0]["Items/".Length..].Replace("Desc", string.Empty);
				if (objectIds.TryGetValue(key, out int id))
					translations.Add(id, words[japaneseColumnIndex]);
			}

			// 例外的に、翻訳が重複する別アイテムのをIDで共有する。
			(int id, string key, int originId)[] remadeItems = [(5502, "GiantMushroom2", 5501), (5503, "AmberLarva2", 5607)];
			foreach (var item in remadeItems)
			{
				if (objectIds.TryGetValue(item.key, out int id) && id == item.id && translations.TryGetValue(item.originId, out string? displayString))
					translations[item.id] = displayString;
			}

			return new ItemCatalogCollection(objectIds.Select(pair => new ItemCatalog(
				pair.Value, pair.Key, translations.GetValueOrDefault(pair.Value, string.Empty))));
		}

		/// <summary>
		/// ObjectId.jsonに依存しない辞書
		/// </summary>
		/// <param name="installPath"></param>
		/// <returns></returns>
		/// <exception cref="InvalidDataException"></exception>
		public static IReadOnlyDictionary<string, string> CreateAllTranslation(string installPath)
		{
            string originLocalizationPath = Path.Combine(installPath, @"localization\Localization.csv");
            string bundledLocalizationPath = Path.Combine(Directory.GetCurrentDirectory(), "Resources", "Localization.csv");
            string localizationPath = File.Exists(originLocalizationPath) ? originLocalizationPath : bundledLocalizationPath;
            List<string[]> resources = File.ReadAllLines(localizationPath)
                .Select(line => line.Split('\t')).ToList();
            string[] header = resources.First();
            int japaneseColumnIndex = Array.IndexOf(header, "Japanese");
            if (japaneseColumnIndex < 0)
                throw new InvalidDataException($"Japanese column not found in {localizationPath}");
            return FixLineFeed(resources, header.Length).Skip(1)
                .Where(words => words.Length >= header.Length)
                .ToDictionary(words => words[0], words => words[japaneseColumnIndex]);
        }

        /// <summary>
        /// リソースファイル中の無意味な改行コードの混入を修正します。
        /// </summary>
        /// <param name="languageResources"></param>
        /// <returns></returns>
		private static List<string[]> FixLineFeed(List<string[]> languageResources, int resourceColumnsCount)
		{
			string lastKey = @"youAreInGuestMode";
			for (int i = 0; i < languageResources.Count; i++)
			{
				string[] keyResource = languageResources[i];
				if (keyResource[0] == lastKey)
				{
					break; // 最後の行に到達したら終了
				}
				if (keyResource.Length < resourceColumnsCount)
				{
					if (keyResource.Length is 1 ||
						(keyResource.Length >= 2 && keyResource[1] is not "Text"))
					{
						// 単一で改行された行、もしくは行中に複数のカラムが残っているが先頭から始まっていない場合は前の行と連結する
						string fixedLine = string.Join('\t', languageResources[i - 1]) + string.Join('\t', languageResources[i]);
						languageResources[i - 1] = fixedLine.Split('\t');
						// 前の行に連結完了した現在行は削除する
						languageResources.RemoveAt(i);
						i--;
					}
					else if (keyResource.Length >= 2 && keyResource[1] is "Text")
					{
						// 行の途中での改行は次の行と連結する
						string fixedLine = string.Join('\t', languageResources[i]) + string.Join('\t', languageResources[i + 1]);
						languageResources[i] = fixedLine.Split('\t');
						// 現在の行に連結完了した次の行は削除する
						languageResources.RemoveAt(i + 1);
					}
				}
			}
			return languageResources;
		}

		/// <summary>
		/// 翻訳用リソースのみを抽出、ただしアイテムに限らず全てのリソースを対象とする。
		/// </summary>
		private static void OutPutJapaneseResource(string installPath, string outputPath)
		{
			string localizationPath = Path.Combine(installPath, @"localization\Localization.csv");
			if (!File.Exists(localizationPath)) return;

			List<string[]> languageResourceTwo = File.ReadAllLines(localizationPath)
				.Select(line => line.Split('\t'))
				.ToList();

			string[] header = languageResourceTwo.First();
			int japaneseColumnIndex = Array.IndexOf(header, "Japanese");
			if (japaneseColumnIndex < 0)
				throw new InvalidDataException($"Japanese column not found in {localizationPath}");
			List<string> trancelation = FixLineFeed(languageResourceTwo, header.Length)
				.Select(words => string.Join("\t", words[0], words[japaneseColumnIndex], words[3]))
				.ToList();

			outputPath = Path.Combine(outputPath, "TwoLanguageResource.tsv");
			File.WriteAllLines(outputPath, trancelation, Encoding.UTF8);
			Console.WriteLine($"TSVファイルが出力されました: {outputPath}");
		}
	}
}
