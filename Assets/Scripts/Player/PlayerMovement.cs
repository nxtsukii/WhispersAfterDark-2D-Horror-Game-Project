using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private DialogueUI dialogueUI;

    private Rigidbody2D playerRigidbody;
    private Animator animator;
    private Vector2 movement;
    public Vector2 FacingDirection { get; private set; } = Vector2.down;

    private bool cutsceneLocked = false;

    private bool IsMovementLocked =>
        cutsceneLocked ||
        (dialogueUI != null && dialogueUI.IsOpen);

    private void Awake()
    {
        playerRigidbody = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>();

        // Miyato faces downward when the game begins.
        animator.SetFloat("LastMoveX", 0f);
        animator.SetFloat("LastMoveY", -1f);
    }

    private void Update()
    {
        if (IsMovementLocked)
        {
            movement = Vector2.zero;
        }
        else
        {
            movement.x = Input.GetAxisRaw("Horizontal");
            movement.y = Input.GetAxisRaw("Vertical");

            movement = movement.normalized;
        }

        animator.SetFloat("MoveX", movement.x);
        animator.SetFloat("MoveY", movement.y);
        animator.SetFloat("Speed", movement.sqrMagnitude);

        if (movement != Vector2.zero)
        {
            FacingDirection = movement;

            animator.SetFloat("LastMoveX", movement.x);
            animator.SetFloat("LastMoveY", movement.y);
        }
    }

    private void FixedUpdate()
    {
        if (IsMovementLocked)
        {
            movement = Vector2.zero;
        }

        playerRigidbody.MovePosition(
            playerRigidbody.position
            + movement * moveSpeed * Time.fixedDeltaTime
        );
    }

    public void SetCutsceneLocked(bool locked)
    {
        cutsceneLocked = locked;

        if (locked)
        {
            movement = Vector2.zero;
        }
    }

    public void SetCutscenePose(Vector3 position, NPCFacing.Direction facing)
    {
        // Stop any previous movement.
        movement = Vector2.zero;
        playerRigidbody.linearVelocity = Vector2.zero;

        // Move Miyato to the cutscene position.
        playerRigidbody.position = new Vector2(
            position.x, position.y
        );

        Vector2 direction = facing switch
        {
            NPCFacing.Direction.Right => Vector2.right,
            NPCFacing.Direction.Left => Vector2.left,
            NPCFacing.Direction.Up => Vector2.up,
            _ => Vector2.down
        };

        FacingDirection = direction;

        // Set the idle animation and facing direction.
        animator.SetFloat("MoveX", 0f);
        animator.SetFloat("MoveY", 0f);
        animator.SetFloat("Speed", 0f);

        animator.SetFloat("LastMoveX", direction.x);
        animator.SetFloat("LastMoveY", direction.y);
    }
}