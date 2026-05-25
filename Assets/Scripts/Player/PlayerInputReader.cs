using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
public class PlayerInputReader : MonoBehaviour
{

    private PlayerInput playerInput;

    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction runAction;
    private InputAction attackAction;
    private InputAction interactAction;
    private InputAction toggleInventoryAction;
    private InputAction useSelectedItemAction;
    private InputAction undoPickUpAction;

    public Vector2 MoveInput { get; private set; }
    public bool JumpInput { get; private set; }
    public bool RunInput { get; private set; }
    public bool AttackInput { get; private set; }
    public bool InteractInput { get; private set; }
    public bool ToggleInventoryPressedThisFrame { get; private set; }
    public bool UseSelectedItemPressedThisFrame { get; private set; }
    public bool UndoPickUpPressedThisFrame { get; private set; }

    [Header("액션 이름")]
    [SerializeField]
    private string moveActionName = "Move";
    [SerializeField]
    private string jumpActionName = "Jump";
    [SerializeField]
    private string runActionName = "Run";
    [SerializeField]
    private string attackActionName = "Attack";
    [SerializeField]
    private string interactActionName = "Interact";
    [SerializeField]
    private string toggleInventoryActionName = "ToggleInventory";
    [SerializeField]
    private string useSelectedItemActionName = "UseSelectedItem";
    [SerializeField]
    private string undoPickUpActionName = "UndoPickUp";

    private void Awake()
    {

        if (playerInput == null)
        {

            playerInput = GetComponent<PlayerInput>();

        }

        ResolveAction();

    }

    private void Update()
    {

        MoveInput = moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero;
        JumpInput = jumpAction != null && jumpAction.WasPressedThisFrame();
        RunInput = runAction != null && runAction.ReadValue<float>() > 0.5f;
        AttackInput = attackAction != null && attackAction.WasPressedThisFrame();
        InteractInput = interactAction != null && interactAction.WasPressedThisFrame();
        ToggleInventoryPressedThisFrame = toggleInventoryAction != null && toggleInventoryAction.WasPressedThisFrame();
        UseSelectedItemPressedThisFrame = useSelectedItemAction != null && useSelectedItemAction.WasPressedThisFrame();
        UndoPickUpPressedThisFrame = undoPickUpAction != null && undoPickUpAction.WasPressedThisFrame();

    }

    private void ResolveAction()
    {

        if (playerInput == null || playerInput.actions == null)
        {

            Debug.LogWarning("[PlayerInputReader] PlayerInput 나 액션에 문제가 있습니다");

            return;

        }

        moveAction = FindAction(moveActionName);
        jumpAction = FindAction(jumpActionName);
        runAction = FindAction(runActionName);
        attackAction = FindAction(attackActionName);
        interactAction = FindAction(interactActionName);
        toggleInventoryAction = FindAction(toggleInventoryActionName);
        useSelectedItemAction = FindAction(useSelectedItemActionName);
        undoPickUpAction = FindAction(undoPickUpActionName);

    }

    private InputAction FindAction(string actionName)
    {

        if (string.IsNullOrWhiteSpace(actionName))
        {

            Debug.LogWarning("[PlayerInputReader] 액션 이름이 이상합니다");

            return null;

        }

        InputAction action = playerInput.actions.FindAction(actionName, false);

        if (action == null)
        {

            Debug.LogWarning($"'{actionName}' 액션이 PlayerInput에 없습니다");

        }

        return action;

    }

}