using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
public class PlayerInputReader : MonoBehaviour
{

    private PlayerInput playerInput;

    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction runAction;

    public Vector2 MoveInput { get; private set; }
    public bool JumpInput { get; private set; }
    public bool RunInput { get; private set; }

    [Header("액션 이름")]
    [SerializeField]
    private string moveActionName = "Move";
    [SerializeField]
    private string jumpActionName = "Jump";
    [SerializeField]
    private string runActionName = "Run";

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