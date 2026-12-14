using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    public float crouchSpeed = 2f;

    public Collider2D lowFence;
    public Collider2D secondLowFence;

    private Collider2D playerCollider;
    private bool isCrouching;
    private bool passingLowFence;
    private bool passingSecondFence;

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
        animator.SetBool("isMoving", movement.magnitude > 0);

        animator.SetBool("isCrouching",
            isCrouching || passingLowFence || passingSecondFence);
    }

    void CheckFence(Collider2D fence, ref bool passing)
    {
        if (fence == null || playerCollider == null)
        {
            passing = false;
            return;
        }

        ColliderDistance2D gap = playerCollider.Distance(fence);

        bool shouldIgnore = isCrouching ||
            (passing && gap.isValid && gap.distance <= 0.02f);

        Physics2D.IgnoreCollision(
            playerCollider, fence, shouldIgnore
        );

        passing = shouldIgnore;
    }

    void FixedUpdate()
    {
        CheckFence(lowFence, ref passingLowFence);
        CheckFence(secondLowFence, ref passingSecondFence);

        Vector2 direction = movement.normalized;

        float currentSpeed =
            (isCrouching || passingLowFence || passingSecondFence)
            ? crouchSpeed : speed;

        rb.MovePosition(
            rb.position + direction * currentSpeed * Time.fixedDeltaTime
        );
    }
}
