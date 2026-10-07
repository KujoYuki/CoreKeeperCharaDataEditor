using System.Collections.ObjectModel;

namespace CKCharaDataEditor.Models.Items
{
    public sealed record ItemCatalog(int Id, string Key, string DisplayString);

    public sealed class ItemCatalogCollection
    {
        public static ItemCatalogCollection Empty { get; } = new([]);

        public IReadOnlyList<ItemCatalog> Items { get; }
        public IReadOnlyDictionary<int, ItemCatalog> ById { get; }
        public IReadOnlyDictionary<string, ItemCatalog> ByKey { get; }
        /// <summary>
        /// 同じ表示名が複数ある場合は、最も小さい ID のレコードを保持します。空の表示名は含みません。
        /// </summary>
        public IReadOnlyDictionary<string, ItemCatalog> ByDisplayString { get; }

        public ItemCatalogCollection(IEnumerable<ItemCatalog> items)
        {
            ItemCatalog[] itemArray = items.OrderBy(item => item.Id).ToArray();
            Items = Array.AsReadOnly(itemArray);
            ById = new ReadOnlyDictionary<int, ItemCatalog>(itemArray.ToDictionary(item => item.Id));
            ByKey = new ReadOnlyDictionary<string, ItemCatalog>(itemArray.ToDictionary(item => item.Key));
            ByDisplayString = new ReadOnlyDictionary<string, ItemCatalog>(itemArray
                .Where(item => !string.IsNullOrEmpty(item.DisplayString))
                .GroupBy(item => item.DisplayString, StringComparer.Ordinal)
                .ToDictionary(group => group.Key, group => group.First(), StringComparer.Ordinal));
        }
    }
}
