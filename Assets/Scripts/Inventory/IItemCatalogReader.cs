public interface IItemCatalogReader
{

    bool TryGetEntry(string itemID, out ItemCatalogEntry entry);

    bool IsRegistered(string itemID);

    int GetMaxStack(string itemID);

    string ResolveItemName(string itemID);

}