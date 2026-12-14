using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    public float crouchSpeed = 2f;
    private bool isCrouching;

    public Collider2D lowFence;
    private Collider2D playerCollider;
    private bool passingLowFence;

    private Animator animator;
    private Rigidbody2D rb;
    private Vector2 movement;

    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<Collider2D>();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        movement = context.ReadValue<Vector2>();
    }

    public void OnCrouch(InputAction.CallbackContext context)
    {
        if (context.performed)
            isCrouching = true;

        if (context.canceled)
            isCrouching = false;
    }

    void Update()
    {
        bool isMoving = movement.magnitude > 0;
        animator.SetBool("isMoving", isMoving);
        animator.SetBool("isCrouching", isCrouching || passingLowFence);
    }

    void FixedUpdate()
    {
        Vector2 direction = movement.normalized;
        if (lowFence != null && playerCollider != null)
        {
            ColliderDistance2D gap =
                playerCollider.Distance(lowFence);

            bool shouldIgnore = isCrouching ||
                (passingLowFence && gap.isValid &&
                 gap.distance <= 0.02f);

            Physics2D.IgnoreCollision(
                playerCollider, lowFence, shouldIgnore
            );

            passingLowFence = shouldIgnore;
        }

        float currentSpeed =
            (isCrouching || passingLowFence)
            ? crouchSpeed : speed;

        rb.MovePosition(
            rb.position + direction * currentSpeed * Time.fixedDeltaTime
        );
    }
}


