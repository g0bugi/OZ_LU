using UnityEngine;

public class DamageZone : MonoBehaviour
{

    [Header("데미지")]
    [SerializeField]
    private int damage = 10;

    [SerializeField]
    private float damageInterval = 1f;

    private PlayerHealth currentPlayerHealth;

    private int playerColliderCount;

    private float nextDamageTime;

    private void Update()
    {

        if (currentPlayerHealth == null)
        {

            return;

        }

        if (currentPlayerHealth.IsDead)
        {

            return;

        }

        if (Time.time < nextDamageTime)
        {

            return;

        }

        currentPlayerHealth.TakeDamage(damage, gameObject);

        nextDamageTime = Time.time + damageInterval;

    }

    private void OnTriggerEnter(Collider other)
    {

        PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();

        if (playerHealth == null)
        {

            return;

        }

        if (currentPlayerHealth == null)
        {

            currentPlayerHealth = playerHealth;
            playerColliderCount = 0;
            nextDamageTime = Time.time + damageInterval;

            Debug.Log("[DamageZone] 플레이어가 데미지 구역에 들어왔습니다.");

        }

        if (currentPlayerHealth == playerHealth)
        {

            playerColliderCount++;

        }

    }

    private void OnTriggerExit(Collider other)
    {

        PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();

        if (playerHealth == null)
        {

            return;

        }

        if (playerHealth != currentPlayerHealth)
        {

            return;

        }

        playerColliderCount--;

        if (playerColliderCount <= 0)
        {

            currentPlayerHealth = null;
            playerColliderCount = 0;

            Debug.Log("[DamageZone] 플레이어가 데미지 구역에서 나갔습니다.");

        }

    }

}