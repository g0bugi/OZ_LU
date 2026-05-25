using UnityEngine;

public class InventoryCommandRouter : MonoBehaviour
{

    [Header("References")]
    [SerializeField]
    private PlayerInputReader playerInputReader;

    [SerializeField]
    private PlayerInventory playerInventory;

    [Header("Inventory UI")]
    [SerializeField]
    private GameObject inventoryUIPanel;

    [SerializeField]
    private InventoryGridUI inventoryGridUI;

    [SerializeField]
    private bool hideInventoryOnStart = true;

    private void Awake()
    {

        if (playerInputReader == null)
        {

            playerInputReader = GetComponent<PlayerInputReader>();

        }

        if (playerInventory == null)
        {

            playerInventory = GetComponent<PlayerInventory>();

        }

        if (inventoryGridUI == null && inventoryUIPanel != null)
        {

            inventoryGridUI = inventoryUIPanel.GetComponentInChildren<InventoryGridUI>(true);

        }

    }

    private void Start()
    {

        if (hideInventoryOnStart && inventoryUIPanel != null)
        {

            inventoryUIPanel.SetActive(false);

        }

    }

    private void Update()
    {

        if (playerInputReader == null || playerInventory == null)
        {

            return;

        }

        if (playerInputReader.ToggleInventoryPressedThisFrame)
        {

            ToggleInventoryPanel();

        }

        if (playerInputReader.UseSelectedItemPressedThisFrame)
        {

            UseSelectedItem();

        }

        if (playerInputReader.UndoPickUpPressedThisFrame)
        {

            playerInventory.UndoLastPickUp();

        }

    }

    public void ToggleInventoryPanel()
    {

        if (inventoryUIPanel == null)
        {

            Debug.LogWarning("[InventoryCommandRouter] Inventory UI Panel이 비어 있습니다.");

            return;

        }

        bool willShow = !inventoryUIPanel.activeSelf;

        inventoryUIPanel.SetActive(willShow);

        if (willShow)
        {

            RefreshInventoryGridIfPossible();

        }

    }

    public void UseSelectedItem()
    {

        if (playerInventory == null)
        {

            return;

        }

        playerInventory.UseSelectedItem();

    }

    public void RefreshInventoryGridIfPossible()
    {

        InventoryGridUI grid = inventoryGridUI;

        if (grid == null && inventoryUIPanel != null)
        {

            grid = inventoryUIPanel.GetComponentInChildren<InventoryGridUI>(true);

        }

        if (grid != null)
        {

            grid.RefreshDisplay();

        }

    }

}