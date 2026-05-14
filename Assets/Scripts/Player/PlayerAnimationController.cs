using UnityEngine;

public class PlayerAnimationController : MonoBehaviour
{

    [Header("참조")]
    [SerializeField]
    private Animator animator;
    [SerializeField]
    private Rigidbody rb;
    [SerializeField]
    private PlayerMovement playerMovement;
    [SerializeField]
    private PlayerInputReader inputReader;

    [Header("파라미터 이름")]
    [SerializeField]
    private string moveSpeedParameterName = "MoveSpeed";
    [SerializeField]
    private string isGroundedParameterName = "IsGrounded";
    [SerializeField]
    private string yVelocityParameterName = "YVelocity";
    [SerializeField]
    private string attackTriggerName = "Attack";

    private int moveSpeedHash;
    private int isGroundedHash;
    private int yVelocityHash;
    private int attackTriggerHash;

    private void Awake()
    {

        if (animator == null)
        {

            animator = GetComponentInChildren<Animator>();

        }

        if (rb == null)
        {

            rb = GetComponent<Rigidbody>();

        }

        if (playerMovement == null)
        {

            playerMovement = GetComponent<PlayerMovement>();

        }

        if (inputReader == null)
        {

            inputReader = GetComponent<PlayerInputReader>();

        }

        moveSpeedHash = Animator.StringToHash(moveSpeedParameterName);
        isGroundedHash = Animator.StringToHash(isGroundedParameterName);
        yVelocityHash = Animator.StringToHash(yVelocityParameterName);
        attackTriggerHash = Animator.StringToHash(attackTriggerName);

    }

    private void Update()
    {

        if (animator == null || rb == null || playerMovement == null || inputReader == null)
        {

            return;

        }

        float moveSpeed = 0f;

        if (inputReader.MoveInput.sqrMagnitude >= 0.01f)
        {

            moveSpeed = inputReader.RunInput ? 1f : 0.5f;

        }

        animator.SetFloat(moveSpeedHash, moveSpeed);
        animator.SetBool(isGroundedHash, playerMovement.IsGrounded);
        animator.SetFloat(yVelocityHash, rb.linearVelocity.y);

    }

    public void PlayAttack()
    {

        if (animator == null)
        {

            return;

        }

        animator.ResetTrigger(attackTriggerHash);
        animator.SetTrigger(attackTriggerHash);

    }

}