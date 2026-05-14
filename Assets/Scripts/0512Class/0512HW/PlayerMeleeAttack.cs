using UnityEngine;

[RequireComponent(typeof(PlayerInputReader))]
public class PlayerMeleeAttack : MonoBehaviour
{

    [Header("참조")]
    [SerializeField]
    private PlayerInputReader inputReader;

    [SerializeField]
    private PlayerAnimationController animationController;

    [Header("Attack")]
    [SerializeField]
    private Transform attackPoint;

    [SerializeField]
    private float attackRadius = 1.8f;

    [SerializeField]
    private int damage = 15;

    [SerializeField]
    private LayerMask enemyMask;

    [SerializeField]
    private float attackCooldown = 0.5f;

    [Header("Debug")]
    [SerializeField]
    private bool drawGizmos = true;

    private float lastAttackTime = -999f;

    private Collider[] hitResults = new Collider[10];

    private EnemyHealth[] damagedEnemies = new EnemyHealth[10];

    private void Awake()
    {

        if (inputReader == null)
        {

            inputReader = GetComponent<PlayerInputReader>();

        }

        if (animationController == null)
        {

            animationController = GetComponent<PlayerAnimationController>();

        }

    }

    private void Update()
    {

        if (inputReader == null)
        {

            return;

        }

        if (inputReader.AttackInput)
        {

            TryAttack();

        }

    }

    private void TryAttack()
    {

        if (Time.time < lastAttackTime + attackCooldown)
        {

            Debug.Log("[PlayerMeleeAttack] 아직 공격 쿨타임 중입니다.");

            return;

        }

        lastAttackTime = Time.time;

        if (animationController != null)
        {

            animationController.PlayAttack();

        }

        Attack();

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