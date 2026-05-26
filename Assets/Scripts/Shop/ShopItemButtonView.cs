using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopItemButtonView : MonoBehaviour
{

    [Header("References")]
    [SerializeField]
    private Button button;

    [SerializeField]
    private TextMeshProUGUI itemNameText;

    [SerializeField]
    private TextMeshProUGUI amountText;

    [SerializeField]
    private TextMeshProUGUI priceText;

    private ShopItemEntry shopItemEntry;

    private Action<ShopItemEntry> clickCallback;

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

            button.onClick.AddListener(OnButtonClicked);

        }

    }

    private void OnDisable()
    {

        if (button != null)
        {

            button.onClick.RemoveListener(OnButtonClicked);

        }

    }

    public void Bind(ShopItemEntry entry, string itemName, Action<ShopItemEntry> onClick)
    {

        shopItemEntry = entry;
        clickCallback = onClick;

        if (itemNameText != null)
        {

            itemNameText.text = itemName;

        }

        if (amountText != null)
        {

            amountText.text = $"x{entry.amount}";

        }

        if (priceText != null)
        {

            priceText.text = $"{entry.price} Coin";

        }

    }

    private void OnButtonClicked()
    {

        clickCallback?.Invoke(shopItemEntry);

    }

}