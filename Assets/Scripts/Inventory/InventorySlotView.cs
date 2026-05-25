using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventorySlotView : MonoBehaviour
{

    [Header("References")]
    [SerializeField]
    private Button button;

    [Header("Display")]
    [SerializeField]
    private Image iconImage;

    [SerializeField]
    private TMP_Text amountText;

    [SerializeField]
    private GameObject emptyVisual;

    [SerializeField]
    private GameObject selectedVisual;

    private PlayerInventory inventory;

    private int slotIndex = -1;

    private void Awake()
    {

        if (button == null)
        {

            button = GetComponent<Button>();

        }

    }

    private void OnEnable()
    {

        if (button != null)
        {

            button.onClick.AddListener(OnSlotClicked);

        }

    }

    private void OnDisable()
    {

        if (button != null)
        {

            button.onClick.RemoveListener(OnSlotClicked);

        }

    }

    public void Bind(InventorySlotData slot, PlayerInventory targetInventory, int targetSlotIndex)
    {

        inventory = targetInventory;
        slotIndex = targetSlotIndex;

        UpdateSelectedVisual();

        if (slot.IsEmpty)
        {

            SetEmptyVisual();

            return;

        }

        if (emptyVisual != null)
        {

            emptyVisual.SetActive(false);

        }

        ItemCatalogEntry entry = default;

        bool hasCatalogEntry = inventory != null && inventory.TryGetCatalogEntry(slot.itemId, out entry);

        if (iconImage != null)
        {

            Sprite iconSprite = hasCatalogEntry ? entry.icon : null;

            iconImage.enabled = iconSprite != null;
            iconImage.sprite = iconSprite;

            if (hasCatalogEntry)
            {

                iconImage.color = entry.iconTint.a < 0.01f ? Color.white : entry.iconTint;

            }
            else
            {

                iconImage.color = Color.white;

            }

        }

        if (amountText != null)
        {

            amountText.gameObject.SetActive(true);
            amountText.text = slot.amount > 1 ? slot.amount.ToString() : string.Empty;

        }

    }

    private void OnSlotClicked()
    {

        if (inventory == null)
        {

            return;

        }

        inventory.SelectSlot(slotIndex);

    }

    private void SetEmptyVisual()
    {

        if (iconImage != null)
        {

            iconImage.enabled = false;
            iconImage.sprite = null;

        }

        if (amountText != null)
        {

            amountText.text = string.Empty;
            amountText.gameObject.SetActive(false);

        }

        if (emptyVisual != null)
        {

            emptyVisual.SetActive(true);

        }

    }

    private void UpdateSelectedVisual()
    {

        if (selectedVisual == null || inventory == null)
        {

            return;

        }

        selectedVisual.SetActive(inventory.SelectedSlotIndex == slotIndex);

    }

}