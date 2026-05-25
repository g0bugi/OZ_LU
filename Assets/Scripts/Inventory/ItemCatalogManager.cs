using System.Collections.Generic;
using UnityEngine;

public class ItemCatalogManager : MonoBehaviour, IItemCatalogReader
{

    [Header("Item Catalog")]
    [SerializeField]
    private ItemCatalogEntry[] itemCatalogEntries;

    private readonly Dictionary<string, ItemCatalogEntry> catalogByID = new Dictionary<string, ItemCatalogEntry>();

    private void Awake()
    {

        EnsureCatalogNotEmptyForRuntime();
        BuildCatalogDictionary();

    }

    public bool TryGetEntry(string itemID, out ItemCatalogEntry entry)
    {

        entry = default;

        if (string.IsNullOrWhiteSpace(itemID))
        {

            return false;

        }

        string normalizedID = itemID.Trim();

        return catalogByID.TryGetValue(normalizedID, out entry);

    }

    public bool IsRegistered(string itemID)
    {

        if (string.IsNullOrWhiteSpace(itemID))
        {

            return false;

        }

        return catalogByID.ContainsKey(itemID.Trim());

    }

    public int GetMaxStack(string itemID)
    {

        if (!TryGetEntry(itemID, out ItemCatalogEntry entry))
        {

            return 0;

        }

        return entry.maxStack <= 0 ? int.MaxValue : entry.maxStack;

    }

    public string ResolveItemName(string itemID)
    {

        if (TryGetEntry(itemID, out ItemCatalogEntry entry) && !string.IsNullOrEmpty(entry.displayName))
        {

            return entry.displayName;

        }

        return string.IsNullOrWhiteSpace(itemID) ? string.Empty : itemID.Trim();

    }

    private void EnsureCatalogNotEmptyForRuntime()
    {

        if (itemCatalogEntries != null && itemCatalogEntries.Length > 0)
        {

            return;

        }

        itemCatalogEntries = new[]
        {
            new ItemCatalogEntry
            {
                id = "potion",
                displayName = "체력 포션",
                maxStack = 20,
                category = ItemType.Consumable,
                icon = null,
                iconTint = Color.white
            }
        };

        Debug.LogWarning("[ItemCatalogManager] 카탈로그가 비어 있어서 기본 potion 항목을 생성했습니다.");

    }

    private void BuildCatalogDictionary()
    {

        catalogByID.Clear();

        if (itemCatalogEntries == null || itemCatalogEntries.Length == 0)
        {

            Debug.LogWarning("[ItemCatalogManager] 아이템 카탈로그가 비어 있습니다.");

            return;

        }

        for (int i = 0; i < itemCatalogEntries.Length; i++)
        {

            ItemCatalogEntry entry = itemCatalogEntries[i];

            if (string.IsNullOrWhiteSpace(entry.id))
            {

                Debug.LogWarning($"[ItemCatalogManager] {i}번 항목의 ID가 비어 있습니다.");

                continue;

            }

            string normalizedID = entry.id.Trim();

            if (catalogByID.ContainsKey(normalizedID))
            {

                Debug.LogWarning($"[ItemCatalogManager] ID가 중복되었습니다: {normalizedID}");

                continue;

            }

            ItemCatalogEntry storedEntry = entry;
            storedEntry.id = normalizedID;

            catalogByID.Add(normalizedID, storedEntry);

        }

    }

}