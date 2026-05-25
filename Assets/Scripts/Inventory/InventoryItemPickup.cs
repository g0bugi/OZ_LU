using UnityEngine;

public class InventoryItemPickup : MonoBehaviour
{

    [Header("Item")]
    [SerializeField]
    private string itemId = "potion";

    [SerializeField]
    private int amount = 1;

    private bool isPickedUp;

    private void OnTriggerEnter(Collider other)
    {

        if (isPickedUp)
        {

            return;

        }

        PlayerInventory inventory = other.GetComponentInParent<PlayerInventory>();

        if (inventory == null)
        {

            return;

        }

        bool added = inventory.TryAddItem(itemId, amount);

        if (!added)
        {

            Debug.Log("[InventoryItemPickup] 아이템을 인벤토리에 넣지 못했습니다.");

            return;

        }

        isPickedUp = true;

        Debug.Log($"[InventoryItemPickup] 아이템 획득: {itemId} x {amount}");

        Destroy(gameObject);

    }

}