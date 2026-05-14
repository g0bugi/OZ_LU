using TMPro;
using UnityEngine;

public class PlayerHealthTextUI : MonoBehaviour
{

    [Header("ÂüÁ¶")]
    [SerializeField]
    private PlayerHealth playerHealth;

    [SerializeField]
    private TextMeshProUGUI healthText;

    private void Awake()
    {

        if (healthText == null)
        {

            healthText = GetComponent<TextMeshProUGUI>();

        }

    }

    private void OnEnable()
    {

        if (playerHealth == null)
        {

            playerHealth = FindFirstObjectByType<PlayerHealth>();

        }

        if (playerHealth != null)
        {

            playerHealth.OnHealthChanged += UpdateHealthText;

            UpdateHealthText(playerHealth.CurrentHealth, playerHealth.MaxHealth);

        }

    }

    private void OnDisable()
    {

        if (playerHealth != null)
        {

            playerHealth.OnHealthChanged -= UpdateHealthText;

        }

    }

    private void UpdateHealthText(int currentHealth, int maxHealth)
    {

        if (healthText == null)
        {

            return;

        }

        healthText.text = $"{currentHealth} / {maxHealth}";

    }

}