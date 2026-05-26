using TMPro;
using UnityEngine;

public class PlayerWalletTextUI : MonoBehaviour
{

    [Header("References")]
    [SerializeField]
    private PlayerWallet playerWallet;

    [SerializeField]
    private TextMeshProUGUI coinText;

    [SerializeField]
    private string prefix = "Coin: ";

    private void Awake()
    {

        if (coinText == null)
        {

            coinText = GetComponent<TextMeshProUGUI>();

        }

    }

    private void OnEnable()
    {

        if (playerWallet == null)
        {

            playerWallet = FindFirstObjectByType<PlayerWallet>();

        }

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

    private void UpdateCoinText(int currentCoins)
    {

        if (coinText == null)
        {

            return;

        }

        coinText.text = $"{prefix}{currentCoins}";

    }

}