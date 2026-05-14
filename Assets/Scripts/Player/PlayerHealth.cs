using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{

    [Header("Health")]
    [SerializeField]
    private int maxHealth = 100;

    [SerializeField]
    private int currentHealth;

    [Header("Game Over")]
    [SerializeField]
    private GameObject gameOverTextObject;

    [SerializeField]
    private Behaviour[] componentsToDisableOnDeath;

    [SerializeField]
    private Rigidbody rb;

    public int MaxHealth => maxHealth;
    public int CurrentHealth => currentHealth;
    public bool IsDead => currentHealth <= 0;

    public event Action<int, int> OnHealthChanged;

    private void Awake()
    {

        currentHealth = maxHealth;

        if (rb == null)
        {

            rb = GetComponent<Rigidbody>();

        }

        if (gameOverTextObject != null)
        {

            gameOverTextObject.SetActive(false);

        }

    }

    private void Start()
    {

        NotifyHealthChanged();

    }

    public void TakeDamage(int damage, GameObject attacker)
    {

        if (IsDead)
        {

            return;

        }

        if (damage <= 0)
        {

            return;

        }

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        Debug.Log($"[PlayerHealth] 플레이어 피격. 공격자: {attacker.name}, 대미지: {damage}, 현재 HP: {currentHealth} / {maxHealth}");

        NotifyHealthChanged();

        if (currentHealth <= 0)
        {

            Die();

        }

    }

    public void Heal(int amount)
    {

        if (IsDead)
        {

            return;

        }

        if (amount <= 0)
        {

            return;

        }

        int previousHealth = currentHealth;

        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        int healedAmount = currentHealth - previousHealth;

        Debug.Log($"[PlayerHealth] 플레이어 회복. 회복량: {healedAmount}, 현재 HP: {currentHealth} / {maxHealth}");

        NotifyHealthChanged();

    }

    private void Die()
    {

        Debug.Log("[PlayerHealth] 플레이어 사망. 게임 오버.");

        if (gameOverTextObject != null)
        {

            gameOverTextObject.SetActive(true);

        }

        DisableComponents();

        if (rb != null)
        {

            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

        }

    }

    private void DisableComponents()
    {

        if (componentsToDisableOnDeath == null)
        {

            return;

        }

        for (int i = 0; i < componentsToDisableOnDeath.Length; i++)
        {

            if (componentsToDisableOnDeath[i] == null)
            {

                continue;

            }

            componentsToDisableOnDeath[i].enabled = false;

        }

    }

    private void NotifyHealthChanged()
    {

        OnHealthChanged?.Invoke(currentHealth, maxHealth);

    }

}