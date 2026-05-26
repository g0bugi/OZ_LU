using System;
using UnityEngine;

public class PlayerWallet : MonoBehaviour
{

    [Header("Coin")]
    [SerializeField]
    private int currentCoins = 100;

    public int CurrentCoins => currentCoins;

    public event Action<int> CoinsChanged;

    private void Start()
    {

        NotifyCoinsChanged();

    }

    public bool CanSpend(int amount)
    {

        if (amount < 0)
        {

            return false;

        }

        return currentCoins >= amount;

    }

    public bool Spend(int amount)
    {

        if (amount <= 0)
        {

            return true;

        }

        if (!CanSpend(amount))
        {

            Debug.Log($"[PlayerWallet] 코인이 부족합니다. 필요 코인: {amount}, 현재 코인: {currentCoins}");

            return false;

        }

        currentCoins -= amount;

        Debug.Log($"[PlayerWallet] 코인 사용: {amount}, 남은 코인: {currentCoins}");

        NotifyCoinsChanged();

        return true;

    }

    public void AddCoins(int amount)
    {

        if (amount <= 0)
        {

            return;

        }

        currentCoins += amount;

        Debug.Log($"[PlayerWallet] 코인 획득: {amount}, 현재 코인: {currentCoins}");

        NotifyCoinsChanged();

    }

    private void NotifyCoinsChanged()
    {

        CoinsChanged?.Invoke(currentCoins);

    }

}