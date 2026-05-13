using UnityEngine;

public class PlayerMovement : MonoBehaviour
{

    [Header("참조")]
    private Rigidbody rb;
    private PlayerInputReader inputReader;

    [SerializeField]
    private Transform playerBody;

    [Header("이동")]
    public float walkSpeed = 3f;
    public float runSpeed = 6f;
    public float jumpForce = 3f;

    [Header("회전")]
    [SerializeField]
    private float rotateSpeed = 12f;
    [SerializeField]
    private float modelRotationOffsetY = 0f;

    [Header("그라운드 체크")]
    [SerializeField]
    private Transform groundCheck;
    [SerializeField]
    private float groundCheckRange = 0.2f;
    [SerializeField]
    private LayerMask groundLayer;

    [SerializeField]
    private Direction currentDirection;

    public Direction CurrentDirection => currentDirection;

    public bool IsRunning => inputReader != null && inputReader.RunInput && inputDirection.sqrMagnitude >= 0.01f;

    public float CurrentMoveSpeed => IsRunning ? runSpeed : walkSpeed;

    public bool IsGrounded => IsGroundedCheck();

    private Vector2 inputDirection;

    private void Awake()
    {

        if (rb == null)
        {

            rb = GetComponent<Rigidbody>();

        }

        if (inputReader == null)
        {

            inputReader = GetComponent<PlayerInputReader>();

        }

        if (playerBody == null)
        {

            Animator animator = GetComponentInChildren<Animator>();

            if (animator != null)
            {

                playerBody = animator.transform;

            }

        }

    }

    private void Start()
    {

        currentDirection = Direction.None;

    }

    private void Update()
    {

        inputDirection = inputReader != null ? inputReader.MoveInput : Vector2.zero;

        UpdateDirection();

        RotateBody();

        if (inputReader != null && inputReader.JumpInput && IsGroundedCheck())
        {

            Debug.Log("점프가 실행됩니다");

            Jump();

        }

    }

    private void FixedUpdate()
    {

        Move();

    }

    private void Move()
    {

        Vector2 fixedInputDirection = Vector2.ClampMagnitude(inputDirection, 1f);

        Vector2 currentPosition = new Vector2(rb.position.x, rb.position.z);

        Vector2 newPosition = currentPosition + fixedInputDirection * CurrentMoveSpeed * Time.fixedDeltaTime;

        rb.MovePosition(new Vector3(newPosition.x, rb.position.y, newPosition.y));

    }

    private void RotateBody()
    {

        if (playerBody == null)
        {

            return;

        }

        if (inputDirection.sqrMagnitude < 0.01f)
        {

            return;

        }

        Vector3 lookDirection = new Vector3(inputDirection.x, 0f, inputDirection.y);

        if (lookDirection.sqrMagnitude < 0.01f)
        {

            return;

        }

        Quaternion targetRotation = Quaternion.LookRotation(lookDirection, Vector3.up);

        targetRotation *= Quaternion.Euler(0f, modelRotationOffsetY, 0f);

        playerBody.rotation = Quaternion.Slerp(playerBody.rotation, targetRotation, rotateSpeed * Time.deltaTime);

    }

    private void Jump()
    {

        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

    }

    private bool IsGroundedCheck()
    {

        if (groundCheck == null)
        {

            return false;

        }

        return Physics.CheckSphere(groundCheck.position, groundCheckRange, groundLayer);

    }

    private void UpdateDirection()
    {

        const float deadzoneValue = 0.1f;

        if (inputDirection.sqrMagnitude < 0.01f)
        {

            currentDirection = Direction.None;

            return;

        }

        float x = inputDirection.x;
        float y = inputDirection.y;

        if (x > deadzoneValue)
        {

            if (y > deadzoneValue) currentDirection = Direction.RightUp;

            else if (y < -1 * deadzoneValue) currentDirection = Direction.RightDown;

            else currentDirection = Direction.Right;

        }
        else if (x < -1 * deadzoneValue)
        {

            if (y > deadzoneValue) currentDirection = Direction.LeftUp;

            else if (y < -1 * deadzoneValue) currentDirection = Direction.LeftDown;

            else currentDirection = Direction.Left;

        }
        else
        {

            if (y > deadzoneValue) currentDirection = Direction.Up;

            else if (y < -1 * deadzoneValue) currentDirection = Direction.Down;

            else currentDirection = Direction.None;

        }

    }

    private void OnDrawGizmosSelected()
    {

        if (groundCheck == null)
        {

            return;

        }

        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRange);

    }

}