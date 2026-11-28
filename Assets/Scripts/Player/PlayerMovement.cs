using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private DialogueUI dialogueUI;

    private Rigidbody2D playerRigidbody;
    private Animator animator;
    private Vector2 movement;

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
}