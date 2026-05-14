using TMPro;
using UnityEngine;

[RequireComponent(typeof(PlayerInputReader))]
public class PlayerInteractionRaycaster : MonoBehaviour
{

    [Header("참조")]
    [SerializeField]
    private PlayerInputReader inputReader;

    [SerializeField]
    private Transform rayOrigin;

    [SerializeField]
    private Transform facingTransform;

    [SerializeField]
    private TextMeshProUGUI promptText;

    [Header("Raycast")]
    [SerializeField]
    private float rayHeight = 1.2f;

    [SerializeField]
    private float rayForwardOffset = 0.3f;

    [SerializeField]
    private float maxDistance = 4f;

    [SerializeField]
    private LayerMask detectionMask;

    private IInteractable currentInteractable;
    private Collider currentCollider;

    private void Awake()
    {

        if (inputReader == null)
        {

            inputReader = GetComponent<PlayerInputReader>();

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

        Ray ray = CreateRay();

        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance, detectionMask, QueryTriggerInteraction.Collide))
        {

            IInteractable interactable = FindInteractable(hit.collider);

            if (interactable != null)
            {

                SetCurrentTarget(interactable, hit.collider);

                return;

            }

        }

        ClearCurrentTarget();

    }

    private Ray CreateRay()
    {

        Vector3 direction = GetFacingDirection();
        Vector3 origin = GetRayOrigin(direction);

        return new Ray(origin, direction);

    }

    private Vector3 GetFacingDirection()
    {

        if (facingTransform != null)
        {

            return facingTransform.forward.normalized;

        }

        if (rayOrigin != null)
        {

            return rayOrigin.forward.normalized;

        }

        return transform.forward.normalized;

    }

    private Vector3 GetRayOrigin(Vector3 direction)
    {

        if (rayOrigin != null)
        {

            return rayOrigin.position;

        }

        return transform.position + Vector3.up * rayHeight + direction * rayForwardOffset;

    }

    private void CheckInteractionInput()
    {

        if (inputReader == null)
        {

            return;

        }

        if (!inputReader.InteractInput)
        {

            return;

        }

        if (currentInteractable == null)
        {

            Debug.Log("[PlayerInteractionRaycaster] 상호작용 대상이 없습니다.");

            return;

        }

        Debug.Log($"[PlayerInteractionRaycaster] 상호작용 실행: {currentCollider.name}");

        currentInteractable.Interact(gameObject);

        ClearCurrentTarget();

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

        return null;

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

}