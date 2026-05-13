using UnityEngine;

public class PlayerAnimationController : MonoBehaviour
{

    [Header("ÂüÁ¶")]
    [SerializeField]
    private Animator animator;
    [SerializeField]
    private Rigidbody rb;
    [SerializeField]
    private PlayerMovement playerMovement;
    [SerializeField]
    private PlayerInputReader inputReader;

    private int moveSpeedHash;
    private int isGroundedHash;
    private int yVelocityHash;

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

        moveSpeedHash = Animator.StringToHash("MoveSpeed");
        isGroundedHash = Animator.StringToHash("IsGrounded");
        yVelocityHash = Animator.StringToHash("YVelocity");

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

}