using System;

[Serializable]
public struct InventorySlotData
{

    public string itemId;
    public int amount;

    public bool IsEmpty => string.IsNullOrEmpty(itemId) || amount <= 0;

}