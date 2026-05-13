
using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class PlayerMeleeAttack : MonoBehaviour
{

    [Header("Attack")]
    [SerializeField]
    private Transform attackPoint;

    [SerializeField]
    private float attackRadius = 1.8f;

    [SerializeField]
    private int damage = 15;

    [SerializeField]
    private LayerMask enemyMask;


    [Header("Input")]

#if ENABLE_INPUT_SYSTEM
    [SerializeField]
    private Key attackKey = Key.F;
#endif


    [Header("Debug")]
    [SerializeField]
    private bool drawGizmos = true;


    private Collider[] hitResults = new Collider[10];

    private EnemyHealth[] damagedEnemies = new EnemyHealth[10];


    private void Update()
    {

        CheckAttackInput();

    }


    private void CheckAttackInput()
    {

#if ENABLE_INPUT_SYSTEM

        if (Keyboard.current == null)
        {

            return;

        }


        if (Keyboard.current[attackKey].wasPressedThisFrame)
        {

            Attack();

        }

#endif

    }


    public void Attack()
    {

        if (attackPoint == null)
        {

            Debug.LogWarning("[PlayerMeleeAttack] AttackPoint가 비어 있습니다.");
            return;

        }


        int hitCount = Physics.OverlapSphereNonAlloc
        (
            attackPoint.position,
            attackRadius,
            hitResults,
            enemyMask,
            QueryTriggerInteraction.Ignore
        );


        if (hitCount <= 0)
        {

            Debug.Log("[PlayerMeleeAttack] 공격 범위 안에 적이 없습니다.");
            return;

        }


        int damagedCount = 0;


        for (int i = 0; i < hitCount; i++)
        {

            if (hitResults[i] == null)
            {

                continue;

            }


            EnemyHealth enemyHealth = hitResults[i].GetComponentInParent<EnemyHealth>();


            if (enemyHealth == null)
            {

                continue;

            }


            if (AlreadyDamaged(enemyHealth, damagedCount))
            {

                continue;

            }


            damagedEnemies[damagedCount] = enemyHealth;
            damagedCount++;

            enemyHealth.TakeDamage(damage, gameObject);

        }


        Debug.Log($"[PlayerMeleeAttack] 공격 완료. 감지 Collider 수: {hitCount}, 실제 피격 Enemy 수: {damagedCount}");


        ClearCache();

    }


    private bool AlreadyDamaged(EnemyHealth target, int count)
    {

        for (int i = 0; i < count; i++)
        {

            if (damagedEnemies[i] == target)
            {

                return true;

            }

        }


        return false;

    }


    private void ClearCache()
    {

        for (int i = 0; i < damagedEnemies.Length; i++)
        {

            damagedEnemies[i] = null;

        }

    }


    private void OnDrawGizmosSelected()
    {

        if (!drawGizmos)
        {

            return;

        }


        if (attackPoint == null)
        {

            return;

        }


        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRadius);

    }

}
