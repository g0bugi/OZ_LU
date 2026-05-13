
using TMPro;
using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class PlayerInteractionRaycaster : MonoBehaviour
{

    private enum RayDirectionMode
    {

        CameraCenter,
        PlayerForward

    }


    [Header("Raycast")]
    [SerializeField]
    private RayDirectionMode rayDirectionMode = RayDirectionMode.PlayerForward;

    [SerializeField]
    private Camera mainCamera;

    [SerializeField]
    private Transform rayOrigin;

    [SerializeField]
    private float playerRayHeight = 1.2f;

    [SerializeField]
    private float playerRayForwardOffset = 0.3f;

    [SerializeField]
    private LayerMask detectionMask;

    [SerializeField]
    private LayerMask obstacleMask;

    [SerializeField]
    private float maxDistance = 4.0f;


    [Header("Input")]

#if ENABLE_INPUT_SYSTEM
    [SerializeField]
    private Key interactKey = Key.R;
#endif


    [Header("UI")]
    [SerializeField]
    private TextMeshProUGUI promptText;


    [Header("Debug")]
    [SerializeField]
    private bool drawDebugRay = true;

    [SerializeField]
    private bool showDebugLog = true;

    [SerializeField]
    private float debugRayDuration = 0.0f;


    private IInteractable currentInteractable;
    private Collider currentCollider;

    private Collider lastLoggedCollider;
    private string lastLoggedReason;


    private void Awake()
    {

        if (mainCamera == null)
        {

            mainCamera = Camera.main;

        }


        ClearPrompt();

    }


    private void Update()
    {

        DetectInteractable();
        CheckInteractionInput();

    }


    private void DetectInteractable()
    {

        Ray ray = CreateInteractionRay();


        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance, detectionMask, QueryTriggerInteraction.Collide))
        {

            IInteractable interactable = FindInteractable(hit.collider);


            if (interactable != null)
            {

                SetCurrentTarget(interactable, hit.collider);
                LogOnce(hit.collider, $"[PlayerInteractionRaycaster] 상호작용 대상 감지: {hit.collider.name} / Layer: {LayerMask.LayerToName(hit.collider.gameObject.layer)} / Distance: {hit.distance}");

                if (drawDebugRay)
                {

                    Debug.DrawLine(ray.origin, hit.point, Color.green, debugRayDuration);

                }


                return;

            }


            if (IsInLayerMask(hit.collider.gameObject.layer, obstacleMask))
            {

                ClearCurrentTarget();
                LogOnce(hit.collider, $"[PlayerInteractionRaycaster] 장애물에 막힘: {hit.collider.name} / Layer: {LayerMask.LayerToName(hit.collider.gameObject.layer)} / Chest가 이 뒤에 있으면 감지되지 않는 것이 정상입니다.");

                if (drawDebugRay)
                {

                    Debug.DrawLine(ray.origin, hit.point, Color.red, debugRayDuration);

                }


                return;

            }


            ClearCurrentTarget();
            LogOnce(hit.collider, $"[PlayerInteractionRaycaster] {hit.collider.name}을/를 맞췄지만 IInteractable을 찾지 못했습니다. ChestInteractable 또는 NpcInteractable이 붙어 있는지 확인하세요.");

            if (drawDebugRay)
            {

                Debug.DrawLine(ray.origin, hit.point, Color.red, debugRayDuration);

            }


            return;

        }


        ClearCurrentTarget();

        lastLoggedCollider = null;
        lastLoggedReason = "";


        if (drawDebugRay)
        {

            Debug.DrawLine(ray.origin, ray.origin + ray.direction * maxDistance, Color.yellow, debugRayDuration);

        }

    }


    private Ray CreateInteractionRay()
    {

        if (rayDirectionMode == RayDirectionMode.CameraCenter && mainCamera != null)
        {

            Vector2 screenCenter = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);

            return mainCamera.ScreenPointToRay(screenCenter);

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

            origin = transform.position + Vector3.up * playerRayHeight + transform.forward * playerRayForwardOffset;
            direction = transform.forward;

        }


        return new Ray(origin, direction.normalized);

    }


    private IInteractable FindInteractable(Collider targetCollider)
    {

        if (targetCollider == null)
        {

            return null;

        }


        MonoBehaviour[] parentBehaviours = targetCollider.GetComponentsInParent<MonoBehaviour>(true);

        for (int i = 0; i < parentBehaviours.Length; i++)
        {

            if (parentBehaviours[i] is IInteractable interactable)
            {

                return interactable;

            }

        }


        MonoBehaviour[] childBehaviours = targetCollider.GetComponentsInChildren<MonoBehaviour>(true);

        for (int i = 0; i < childBehaviours.Length; i++)
        {

            if (childBehaviours[i] is IInteractable interactable)
            {

                return interactable;

            }

        }


        return null;

    }


    private void CheckInteractionInput()
    {

#if ENABLE_INPUT_SYSTEM

        if (Keyboard.current == null)
        {

            return;

        }


        if (Keyboard.current[interactKey].wasPressedThisFrame)
        {

            if (currentInteractable == null)
            {

                Debug.Log("[PlayerInteractionRaycaster] 상호작용 대상이 없습니다.");
                return;

            }


            Debug.Log($"[PlayerInteractionRaycaster] 상호작용 실행 대상: {currentCollider.name}");

            currentInteractable.Interact(gameObject);

            RefreshPrompt();

        }

#endif

    }


    private void SetCurrentTarget(IInteractable interactable, Collider targetCollider)
    {

        currentInteractable = interactable;
        currentCollider = targetCollider;

        RefreshPrompt();

    }


    private void ClearCurrentTarget()
    {

        currentInteractable = null;
        currentCollider = null;

        ClearPrompt();

    }


    private void RefreshPrompt()
    {

        if (promptText == null)
        {

            return;

        }


        if (currentInteractable == null)
        {

            promptText.text = "";
            return;

        }


        promptText.text = currentInteractable.InteractionPrompt;

    }


    private void ClearPrompt()
    {

        if (promptText != null)
        {

            promptText.text = "";

        }

    }


    private bool IsInLayerMask(int layer, LayerMask layerMask)
    {

        return (layerMask.value & (1 << layer)) != 0;

    }


    private void LogOnce(Collider targetCollider, string message)
    {

        if (!showDebugLog)
        {

            return;

        }


        if (lastLoggedCollider == targetCollider && lastLoggedReason == message)
        {

            return;

        }


        lastLoggedCollider = targetCollider;
        lastLoggedReason = message;

        Debug.Log(message);

    }


    private void OnDrawGizmosSelected()
    {

        if (!Application.isPlaying)
        {

            Vector3 origin = transform.position + Vector3.up * playerRayHeight + transform.forward * playerRayForwardOffset;
            Vector3 direction = transform.forward;

            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(origin, origin + direction * maxDistance);

        }

    }

}
