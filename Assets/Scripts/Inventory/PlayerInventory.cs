using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{

    private struct PickUpHistory
    {

        public string itemId;
        public int amount;

    }

    [Header("Inventory")]
    [SerializeField]
    private int slotCapacity = 12;

    [Header("References")]
    [SerializeField]
    private ItemCatalogManager itemCatalogManager;

    [SerializeField]
    private PlayerHealth playerHealth;

    [Header("Use Item")]
    [SerializeField]
    private string healthPotionItemId = "potion";

    [SerializeField]
    private int healthPotionHealAmount = 25;

    [SerializeField]
    private string poisonItemId = "poison";

    [SerializeField]
    private int poisonDamageAmount = 25;

    private readonly List<InventorySlotData> inventorySlots = new List<InventorySlotData>();

    private readonly Stack<PickUpHistory> pickUpHistoryStack = new Stack<PickUpHistory>();

    public event Action InventoryChanged;

    public IReadOnlyList<InventorySlotData> InventorySlots => inventorySlots;

    public int SlotCapacity => slotCapacity;

    public int SelectedSlotIndex { get; private set; } = -1;

    private void Awake()
    {

        if (itemCatalogManager == null)
        {

            itemCatalogManager = FindFirstObjectByType<ItemCatalogManager>();

        }

        if (playerHealth == null)
        {

            playerHealth = GetComponent<PlayerHealth>();

        }

        InitializeSlots();

    }

    public bool TryAddItem(string itemId, int amount)
    {

        if (string.IsNullOrWhiteSpace(itemId))
        {

            Debug.LogWarning("[PlayerInventory] itemId가 비어 있습니다.");

            return false;

        }

        if (amount <= 0)
        {

            Debug.LogWarning("[PlayerInventory] 추가하려는 수량이 0 이하입니다.");

            return false;

        }

        string normalizedId = itemId.Trim();

        if (itemCatalogManager == null || !itemCatalogManager.IsRegistered(normalizedId))
        {

            Debug.LogWarning($"[PlayerInventory] 등록되지 않은 아이템입니다: {normalizedId}");

            return false;

        }

        int remainingAmount = amount;
        int maxStack = itemCatalogManager.GetMaxStack(normalizedId);

        AddToExistingStacks(normalizedId, maxStack, ref remainingAmount);
        AddToEmptySlots(normalizedId, maxStack, ref remainingAmount);

        int addedAmount = amount - remainingAmount;

        if (addedAmount > 0)
        {

            pickUpHistoryStack.Push
            (
                new PickUpHistory
                {
                    itemId = normalizedId,
                    amount = addedAmount
                }
            );

            Debug.Log($"[PlayerInventory] 아이템 획득: {itemCatalogManager.ResolveItemName(normalizedId)} x {addedAmount}");

            NotifyInventoryChanged();

        }

        if (remainingAmount > 0)
        {

            Debug.Log("[PlayerInventory] 인벤토리 공간이 부족합니다.");

        }

        return remainingAmount <= 0;

    }

    public bool UseSelectedItem()
    {

        if (SelectedSlotIndex < 0)
        {

            Debug.Log("[PlayerInventory] 선택된 슬롯이 없습니다.");

            return false;

        }

        return UseSlot(SelectedSlotIndex);

    }

    public bool UseSlot(int slotIndex)
    {

        if (!IsValidSlotIndex(slotIndex))
        {

            Debug.LogWarning("[PlayerInventory] 잘못된 슬롯 번호입니다.");

            return false;

        }

        InventorySlotData slot = inventorySlots[slotIndex];

        if (slot.IsEmpty)
        {

            Debug.Log("[PlayerInventory] 빈 슬롯은 사용할 수 없습니다.");

            return false;

        }

        if (itemCatalogManager == null || !itemCatalogManager.TryGetEntry(slot.itemId, out ItemCatalogEntry entry))
        {

            Debug.LogWarning($"[PlayerInventory] 카탈로그에서 아이템 정보를 찾지 못했습니다: {slot.itemId}");

            return false;

        }

        if (entry.category != ItemType.Consumable)
        {

            Debug.Log($"[PlayerInventory] 사용할 수 없는 아이템입니다: {GetItemName(entry, slot.itemId)}");

            return false;

        }

        if (slot.itemId == healthPotionItemId)
        {

            return UseHealthPotion(slotIndex, entry);

        }

        if (slot.itemId == poisonItemId)
        {

            return UsePoison(slotIndex, entry);

        }

        Debug.Log($"[PlayerInventory] 사용 효과가 구현되지 않은 아이템입니다: {GetItemName(entry, slot.itemId)}");

        return false;

    }

    public void SelectSlot(int slotIndex)
    {

        if (!IsValidSlotIndex(slotIndex))
        {

            Debug.LogWarning("[PlayerInventory] 선택할 수 없는 슬롯입니다.");

            return;

        }

        SelectedSlotIndex = slotIndex;

        InventorySlotData slot = inventorySlots[slotIndex];

        if (slot.IsEmpty)
        {

            Debug.Log($"[PlayerInventory] 빈 슬롯 선택: {slotIndex}");

        }
        else
        {

            string itemName = itemCatalogManager != null ? itemCatalogManager.ResolveItemName(slot.itemId) : slot.itemId;

            Debug.Log($"[PlayerInventory] 슬롯 선택: {slotIndex}, {itemName} x {slot.amount}");

        }

        NotifyInventoryChanged();

    }

    public bool UndoLastPickUp()
    {

        if (pickUpHistoryStack.Count <= 0)
        {

            Debug.Log("[PlayerInventory] 되돌릴 획득 기록이 없습니다.");

            return false;

        }

        PickUpHistory history = pickUpHistoryStack.Pop();

        bool result = RemoveItem(history.itemId, history.amount);

        if (result)
        {

            Debug.Log($"[PlayerInventory] 마지막 획득 취소: {history.itemId} x {history.amount}");

        }

        return result;

    }

    public bool TryGetCatalogEntry(string itemId, out ItemCatalogEntry entry)
    {

        entry = default;

        if (itemCatalogManager == null)
        {

            return false;

        }

        return itemCatalogManager.TryGetEntry(itemId, out entry);

    }

    private void InitializeSlots()
    {

        inventorySlots.Clear();

        int safeCapacity = Mathf.Max(0, slotCapacity);

        for (int i = 0; i < safeCapacity; i++)
        {

            inventorySlots.Add
            (
                new InventorySlotData
                {
                    itemId = string.Empty,
                    amount = 0
                }
            );

        }

    }

    private void AddToExistingStacks(string itemId, int maxStack, ref int remainingAmount)
    {

        for (int i = 0; i < inventorySlots.Count; i++)
        {

            if (remainingAmount <= 0)
            {

                return;

            }

            InventorySlotData slot = inventorySlots[i];

            if (slot.IsEmpty)
            {

                continue;

            }

            if (slot.itemId != itemId)
            {

                continue;

            }

            if (slot.amount >= maxStack)
            {

                continue;

            }

            int space = maxStack - slot.amount;
            int addAmount = Mathf.Min(space, remainingAmount);

            slot.amount += addAmount;
            remainingAmount -= addAmount;

            inventorySlots[i] = slot;

        }

    }

    private void AddToEmptySlots(string itemId, int maxStack, ref int remainingAmount)
    {

        for (int i = 0; i < inventorySlots.Count; i++)
        {

            if (remainingAmount <= 0)
            {

                return;

            }

            InventorySlotData slot = inventorySlots[i];

            if (!slot.IsEmpty)
            {

                continue;

            }

            int addAmount = Mathf.Min(maxStack, remainingAmount);

            inventorySlots[i] = new InventorySlotData
            {
                itemId = itemId,
                amount = addAmount
            };

            remainingAmount -= addAmount;

        }

    }

    private bool UseHealthPotion(int slotIndex, ItemCatalogEntry entry)
    {

        if (playerHealth == null)
        {

            Debug.LogWarning("[PlayerInventory] PlayerHealth가 없습니다.");

            return false;

        }

        if (playerHealth.IsDead)
        {

            Debug.Log("[PlayerInventory] 플레이어가 사망 상태라 아이템을 사용할 수 없습니다.");

            return false;

        }

        if (playerHealth.CurrentHealth >= playerHealth.MaxHealth)
        {

            Debug.Log("[PlayerInventory] 현재 체력이 최대라 HealthPickup을 사용하지 않았습니다.");

            return false;

        }

        playerHealth.Heal(healthPotionHealAmount);

        RemoveItemFromSlot(slotIndex, 1);

        Debug.Log($"[PlayerInventory] 아이템 사용: {GetItemName(entry, healthPotionItemId)}, 회복량: {healthPotionHealAmount}");

        return true;

    }

    private bool UsePoison(int slotIndex, ItemCatalogEntry entry)
    {

        if (playerHealth == null)
        {

            Debug.LogWarning("[PlayerInventory] PlayerHealth가 없습니다.");

            return false;

        }

        if (playerHealth.IsDead)
        {

            Debug.Log("[PlayerInventory] 플레이어가 사망 상태라 아이템을 사용할 수 없습니다.");

            return false;

        }

        playerHealth.TakeDamage(poisonDamageAmount, gameObject);

        RemoveItemFromSlot(slotIndex, 1);

        Debug.Log($"[PlayerInventory] 아이템 사용: {GetItemName(entry, poisonItemId)}, 피해량: {poisonDamageAmount}");

        return true;

    }

    private bool RemoveItem(string itemId, int amount)
    {

        if (string.IsNullOrWhiteSpace(itemId) || amount <= 0)
        {

            return false;

        }

        int remainingAmount = amount;

        for (int i = inventorySlots.Count - 1; i >= 0; i--)
        {

            if (remainingAmount <= 0)
            {

                break;

            }

            InventorySlotData slot = inventorySlots[i];

            if (slot.IsEmpty)
            {

                continue;

            }

            if (slot.itemId != itemId)
            {

                continue;

            }

            int removeAmount = Mathf.Min(slot.amount, remainingAmount);

            slot.amount -= removeAmount;
            remainingAmount -= removeAmount;

            if (slot.amount <= 0)
            {

                slot.itemId = string.Empty;
                slot.amount = 0;

            }

            inventorySlots[i] = slot;

        }

        NotifyInventoryChanged();

        return remainingAmount <= 0;

    }

    private bool RemoveItemFromSlot(int slotIndex, int amount)
    {

        if (!IsValidSlotIndex(slotIndex))
        {

            return false;

        }

        if (amount <= 0)
        {

            return false;

        }

        InventorySlotData slot = inventorySlots[slotIndex];

        if (slot.IsEmpty)
        {

            return false;

        }

        slot.amount -= amount;

        if (slot.amount <= 0)
        {

            slot.itemId = string.Empty;
            slot.amount = 0;

        }

        inventorySlots[slotIndex] = slot;

        NotifyInventoryChanged();

        return true;

    }

    private bool IsValidSlotIndex(int slotIndex)
    {

        return slotIndex >= 0 && slotIndex < inventorySlots.Count;

    }

    private string GetItemName(ItemCatalogEntry entry, string fallbackId)
    {

        if (!string.IsNullOrEmpty(entry.displayName))
        {

            return entry.displayName;

        }

        return fallbackId;

    }

    private void NotifyInventoryChanged()
    {

        InventoryChanged?.Invoke();

    }

}