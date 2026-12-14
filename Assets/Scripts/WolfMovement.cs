using UnityEngine;

public class WolfMovement : MonoBehaviour
{
    public float speed = 2f;
    public float restTime = 1f;

    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private int currentPoint;
    private float restTimer;

    private Vector2[] patrolPoints =
    {
        new Vector2(12f, -5.5f),
        new Vector2(16f, -5.5f),
        new Vector2(16f, -0.5f),
        new Vector2(12f, -0.5f)
    };

    void Start()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (animator.GetBool("isAttacking"))
        {
            animator.SetBool("isMoving", false);
            return;
        }

        if (restTimer > 0)
        {
            restTimer -= Time.deltaTime;
            return;
        }

        Vector2 current = transform.position;
        Vector2 target = patrolPoints[currentPoint];

        if (Vector2.Distance(current, target) < 0.05f)
        {
            animator.SetBool("isMoving", false);

            currentPoint =
                (currentPoint + 1) % patrolPoints.Length;

            restTimer = restTime;
            return;
        }

        animator.SetBool("isMoving", true);

        if (Mathf.Abs(target.x - current.x) > 0.01f)
            spriteRenderer.flipX = target.x < current.x;

        transform.position = Vector2.MoveTowards(
            current,
            target,
            speed * Time.deltaTime
        );
    }
}
