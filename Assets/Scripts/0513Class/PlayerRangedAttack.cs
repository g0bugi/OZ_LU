
using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class PlayerRangedAttack : MonoBehaviour
{

    private enum AimDirectionMode
    {

        CameraCenter,
        CharacterForward

    }


    [Header("Aim")]
    [SerializeField]
    private AimDirectionMode aimDirectionMode = AimDirectionMode.CharacterForward;

    [SerializeField]
    private Camera mainCamera;

    [SerializeField]
    private Transform rayOrigin;

    [SerializeField]
    private float characterRayOriginHeight = 1.2f;

    [SerializeField]
    private float characterRayForwardOffset = 0.3f;


    [Header("Attack")]
    [SerializeField]
    private float maxDistance = 30.0f;

    [SerializeField]
    private int damage = 20;

    [SerializeField]
    private LayerMask hitMask;

    [SerializeField]
    private QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore;


    [Header("Input")]

#if ENABLE_INPUT_SYSTEM
    [SerializeField]
    private string fireActionName = "Fire";

    [SerializeField]
    private bool useMouseLeftButtonFallback = true;
#endif


    [Header("Debug")]
    [SerializeField]
    private bool drawDebugRay = true;

    [SerializeField]
    private bool drawGizmos = true;

    [SerializeField]
    private float debugDrawDuration = 1.0f;


#if ENABLE_INPUT_SYSTEM
    private PlayerInput playerInput;
    private InputAction fireAction;
#endif

    private Vector3 lastRayOrigin;
    private Vector3 lastRayDirection = Vector3.forward;
    private float lastRayDistance;
    private bool hasRaySample;


    private void Awake()
    {

        if (mainCamera == null)
        {

            mainCamera = Camera.main;

        }


#if ENABLE_INPUT_SYSTEM

        playerInput = GetComponent<PlayerInput>();

        if (playerInput != null && playerInput.actions != null)
        {

            fireAction = playerInput.actions.FindAction(fireActionName, false);

        }

#endif

    }


    private void OnEnable()
    {

#if ENABLE_INPUT_SYSTEM

        if (fireAction != null)
        {

            fireAction.performed += OnFireAction;

        }

#endif

    }


    private void OnDisable()
    {

#if ENABLE_INPUT_SYSTEM

        if (fireAction != null)
        {

            fireAction.performed -= OnFireAction;

        }

#endif

    }


    private void Update()
    {

#if ENABLE_INPUT_SYSTEM

        if (fireAction != null)
        {

            return;

        }


        if (!useMouseLeftButtonFallback)
        {

            return;

        }


        if (Mouse.current == null)
        {

            return;

        }


        if (Mouse.current.leftButton.wasPressedThisFrame)
        {

            Fire();

        }

#endif

    }


#if ENABLE_INPUT_SYSTEM

    private void OnFireAction(InputAction.CallbackContext context)
    {

        Fire();

    }

#endif


    public void Fire()
    {

        if (!TryBuildAimRay(out Ray ray))
        {

            Debug.LogWarning("[PlayerRangedAttack] Ray를 만들 수 없습니다. Camera 또는 Ray Origin 설정을 확인하세요.");
            return;

        }


        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance, hitMask, triggerInteraction))
        {

            lastRayOrigin = ray.origin;
            lastRayDirection = ray.direction;
            lastRayDistance = hit.distance;
            hasRaySample = true;


            if (drawDebugRay)
            {

                Debug.DrawLine(ray.origin, hit.point, Color.green, debugDrawDuration);

            }


            Debug.Log($"[PlayerRangedAttack] Hit: {hit.collider.name} / Layer: {LayerMask.LayerToName(hit.collider.gameObject.layer)} / Distance: {hit.distance}");


            EnemyHealth enemyHealth = hit.collider.GetComponentInParent<EnemyHealth>();

            if (enemyHealth != null)
            {

                enemyHealth.TakeDamage(damage, gameObject);
                return;

            }


            Debug.Log("[PlayerRangedAttack] 맞췄지만 EnemyHealth가 없어서 대미지를 주지 않았습니다.");
            return;

        }


        lastRayOrigin = ray.origin;
        lastRayDirection = ray.direction;
        lastRayDistance = maxDistance;
        hasRaySample = true;


        if (drawDebugRay)
        {

            Debug.DrawLine(ray.origin, ray.origin + ray.direction * maxDistance, Color.yellow, debugDrawDuration);

        }


        Debug.Log("[PlayerRangedAttack] 원거리 공격이 아무것도 맞추지 못했습니다.");

    }


    private bool TryBuildAimRay(out Ray ray)
    {

        ray = default;


        if (aimDirectionMode == AimDirectionMode.CameraCenter)
        {

            if (mainCamera == null)
            {

                mainCamera = Camera.main;

            }


            if (mainCamera == null)
            {

                return false;

            }


            Vector2 screenCenter = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);

            ray = mainCamera.ScreenPointToRay(screenCenter);

            return true;

        }


        Vector3 origin;
        Vector3 direction;


        if (rayOrigin != null)
        {

            origin = rayOrigin.position;
            direction = rayOrigin.forward;

        }

        else
        {

            origin = transform.position + Vector3.up * characterRayOriginHeight + transform.forward * characterRayForwardOffset;
            direction = transform.forward;

        }


        ray = new Ray(origin, direction.normalized);

        return true;

    }


    private void OnDrawGizmosSelected()
    {

        if (!drawGizmos)
        {

            return;

        }


        if (Application.isPlaying && hasRaySample)
        {

            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(lastRayOrigin, lastRayOrigin + lastRayDirection * lastRayDistance);
            Gizmos.DrawWireSphere(lastRayOrigin + lastRayDirection * lastRayDistance, 0.15f);

            return;

        }


        Vector3 previewOrigin;
        Vector3 previewDirection;


        if (rayOrigin != null)
        {

            previewOrigin = rayOrigin.position;
            previewDirection = rayOrigin.forward;

        }

        else
        {

            previewOrigin = transform.position + Vector3.up * characterRayOriginHeight + transform.forward * characterRayForwardOffset;
            previewDirection = transform.forward;

        }


        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(previewOrigin, previewOrigin + previewDirection.normalized * maxDistance);

    }

}
