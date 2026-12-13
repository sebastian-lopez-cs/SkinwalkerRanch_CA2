using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    public float crouchSpeed = 2f;
    private bool isCrouching;

    private Animator animator;
    private Rigidbody2D rb;
    private Vector2 movement;

    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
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
        animator.SetBool("isCrouching", isCrouching);
    }

    void FixedUpdate()
    {
        Vector2 direction = movement.normalized;
        float currentSpeed = isCrouching ? crouchSpeed : speed;

        rb.MovePosition(
            rb.position + direction * currentSpeed * Time.fixedDeltaTime
        );
    }
}

