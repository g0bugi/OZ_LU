using System.Collections.Generic;
using UnityEngine;

public class InventoryGridUI : MonoBehaviour
{

    [Header("References")]
    [SerializeField]
    private PlayerInventory inventory;

    [SerializeField]
    private RectTransform slotContainer;

    [SerializeField]
    private InventorySlotView slotPrefab;

    private readonly List<InventorySlotView> slotViewInstances = new List<InventorySlotView>();

    private void Awake()
    {

        if (inventory == null)
        {

            inventory = FindFirstObjectByType<PlayerInventory>();

        }

    }

    private void Start()
    {

        BuildSlotViews();
        RedrawAllSlots();

    }

    private void OnEnable()
    {

        if (inventory != null)
        {

            inventory.InventoryChanged += OnInventoryChanged;

        }

        if (slotViewInstances.Count > 0)
        {

            RedrawAllSlots();

        }

    }

    private void OnDisable()
    {

        if (inventory != null)
        {

            inventory.InventoryChanged -= OnInventoryChanged;

        }

    }

    public void RefreshDisplay()
    {

        RedrawAllSlots();

    }

    private void OnInventoryChanged()
    {

        RedrawAllSlots();

    }

    private void BuildSlotViews()
    {

        if (slotContainer == null || slotPrefab == null)
        {

            Debug.LogWarning("[InventoryGridUI] SlotContainer 또는 SlotPrefab이 비어 있습니다.");

            return;

        }

        if (inventory == null)
        {

            Debug.LogWarning("[InventoryGridUI] Inventory가 비어 있습니다.");

            return;

        }

        for (int childIndex = slotContainer.childCount - 1; childIndex >= 0; childIndex--)
        {

            Destroy(slotContainer.GetChild(childIndex).gameObject);

        }

        slotViewInstances.Clear();

        int capacity = Mathf.Max(0, inventory.SlotCapacity);

        for (int slotIndex = 0; slotIndex < capacity; slotIndex++)
        {

            InventorySlotView slotInstance = Instantiate(slotPrefab, slotContainer);

            slotInstance.gameObject.name = $"Slot_{slotIndex:D2}";

            slotViewInstances.Add(slotInstance);

        }

    }

    private void RedrawAllSlots()
    {

        if (inventory == null || slotViewInstances.Count == 0)
        {

            return;

        }

        IReadOnlyList<InventorySlotData> slots = inventory.InventorySlots;

        for (int viewIndex = 0; viewIndex < slotViewInstances.Count; viewIndex++)
        {

            InventorySlotData slotData = viewIndex < slots.Count
                ? slots[viewIndex]
                : new InventorySlotData { itemId = string.Empty, amount = 0 };

            slotViewInstances[viewIndex].Bind(slotData, inventory, viewIndex);

        }

    }

}