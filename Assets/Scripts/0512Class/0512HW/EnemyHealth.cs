
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{

    [Header("Health")]
    [SerializeField]
    private int maxHealth = 50;

    [SerializeField]
    private int currentHealth;


    private void Awake()
    {

        currentHealth = maxHealth;

    }


    public void TakeDamage(int damage, GameObject attacker)
    {

        if (currentHealth <= 0)
        {

            return;

        }


        currentHealth -= damage;

        Debug.Log($"[EnemyHealth] {name} 피격. 공격자: {attacker.name}, 대미지: {damage}, 남은 HP: {currentHealth}");


        if (currentHealth <= 0)
        {

            Die();

        }

    }


    private void Die()
    {

        Debug.Log($"[EnemyHealth] {name} 사망.");

        Destroy(gameObject);

    }

}
