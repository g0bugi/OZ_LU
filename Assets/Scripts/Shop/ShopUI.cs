using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopUI : MonoBehaviour
{

    [Header("References")]
    [SerializeField]
    private GameObject shopPanel;

    [SerializeField]
    private RectTransform itemButtonContainer;

    [SerializeField]
    private ShopItemButtonView itemButtonPrefab;

    [SerializeField]
    private Button closeButton;

    [SerializeField]
    private TextMeshProUGUI messageText;

    [SerializeField]
    private TextMeshProUGUI coinText;

    [Header("Player")]
    [SerializeField]
    private PlayerInventory playerInventory;

    [SerializeField]
    private PlayerWallet playerWallet;

    [SerializeField]
    private ItemCatalogManager itemCatalogManager;

    [Header("Shop Items")]
    [SerializeField]
    private ShopItemEntry[] shopItems;

    [SerializeField]
    private bool hideOnStart = true;

    private readonly List<ShopItemButtonView> buttonInstances = new List<ShopItemButtonView>();

    private void Awake()
    {

        if (shopPanel == null)
        {

            shopPanel = gameObject;

        }

        if (playerInventory == null)
        {

            playerInventory = FindFirstObjectByType<PlayerInventory>();

        }

        if (playerWallet == null)
        {

            playerWallet = FindFirstObjectByType<PlayerWallet>();

        }

        if (itemCatalogManager == null)
        {

            itemCatalogManager = FindFirstObjectByType<ItemCatalogManager>();

        }

        if (closeButton != null)
        {

            closeButton.onClick.AddListener(Close);

        }

    }

    private void Start()
    {

        BuildShopButtons();

        if (hideOnStart && shopPanel != null)
        {

            shopPanel.SetActive(false);

        }

    }

    private void OnEnable()
    {

        if (playerWallet != null)
        {

            playerWallet.CoinsChanged += UpdateCoinText;

            UpdateCoinText(playerWallet.CurrentCoins);

        }

    }

    private void OnDisable()
    {

        if (playerWallet != null)
        {

            playerWallet.CoinsChanged -= UpdateCoinText;

        }

    }

    public void Open()
    {

        if (shopPanel == null)
        {

            return;

        }

        shopPanel.SetActive(true);

        BuildShopButtons();

        if (playerWallet != null)
        {

            UpdateCoinText(playerWallet.CurrentCoins);

        }

        SetMessage("Choose item.");

    }

    public void Close()
    {

        if (shopPanel == null)
        {

            return;

        }

        shopPanel.SetActive(false);

    }

    public void TryBuy(ShopItemEntry entry)
    {

        if (playerInventory == null)
        {

            SetMessage("You need PlayerInventory.");

            return;

        }

        if (playerWallet == null)
        {

            SetMessage("You need PlayerWallet.");

            return;

        }

        if (itemCatalogManager == null)
        {

            SetMessage("You need ItemCatalogManager.");

            return;

        }

        if (string.IsNullOrWhiteSpace(entry.itemId))
        {

            SetMessage("Item ID is empty.");

            return;

        }

        if (entry.amount <= 0)
        {

            SetMessage("Something is wrong with the item amount.");

            return;

        }

        if (entry.price < 0)
        {

            SetMessage("Something is wrong with the item price.");

            return;

        }

        string normalizedId = entry.itemId.Trim();

        if (!itemCatalogManager.TryGetEntry(normalizedId, out ItemCatalogEntry catalogEntry))
        {

            SetMessage($"Unknown item: {normalizedId}");

            return;

        }

        if (!playerWallet.CanSpend(entry.price))
        {

            SetMessage($"You need more coins. Price: {entry.price}, Current Coins: {playerWallet.CurrentCoins}");

            Debug.Log($"[ShopUI] 구매 실패. 코인 부족: {normalizedId}");

            return;

        }

        bool added = playerInventory.TryAddItem(normalizedId, entry.amount);

        if (!added)
        {

            SetMessage("Not enough inventory space.");

            Debug.Log($"[ShopUI] 구매 실패. 인벤토리 추가 실패: {normalizedId}");

            return;

        }

        bool spent = playerWallet.Spend(entry.price);

        if (!spent)
        {

            SetMessage("Failed to spend coins.");

            return;

        }

        string itemName = string.IsNullOrEmpty(catalogEntry.displayName) ? normalizedId : catalogEntry.displayName;

        SetMessage($"You bought {itemName}.");

        Debug.Log($"[ShopUI] 구매 성공: {itemName} x {entry.amount}, 가격: {entry.price}");

    }

    private void BuildShopButtons()
    {

        if (itemButtonContainer == null || itemButtonPrefab == null)
        {

            return;

        }

        ClearShopButtons();

        if (shopItems == null)
        {

            return;

        }

        for (int i = 0; i < shopItems.Length; i++)
        {

            ShopItemEntry entry = shopItems[i];

            ShopItemButtonView buttonView = Instantiate(itemButtonPrefab, itemButtonContainer);

            buttonView.gameObject.name = $"ShopItemButton_{i:D2}";

            string itemName = ResolveItemName(entry.itemId);

            buttonView.Bind(entry, itemName, TryBuy);

            buttonInstances.Add(buttonView);

        }

    }

    private void ClearShopButtons()
    {

        for (int i = 0; i < buttonInstances.Count; i++)
        {

            if (buttonInstances[i] != null)
            {

                Destroy(buttonInstances[i].gameObject);

            }

        }

        buttonInstances.Clear();

        if (itemButtonContainer == null)
        {

            return;

        }

        for (int i = itemButtonContainer.childCount - 1; i >= 0; i--)
        {

            Destroy(itemButtonContainer.GetChild(i).gameObject);

        }

    }

    private string ResolveItemName(string itemId)
    {

        if (itemCatalogManager == null)
        {

            return itemId;

        }

        return itemCatalogManager.ResolveItemName(itemId);

    }

    private void UpdateCoinText(int currentCoins)
    {

        if (coinText == null)
        {

            return;

        }

        coinText.text = $"Coin: {currentCoins}";

    }

    private void SetMessage(string message)
    {

        if (messageText != null)
        {

            messageText.text = message;

        }

        Debug.Log($"[ShopUI] {message}");

    }

}