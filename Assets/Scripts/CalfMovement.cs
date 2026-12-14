using UnityEngine;

public class CalfMovement : MonoBehaviour
{
    public float speed = 1.5f;

    public float minX = 12f;
    public float maxX = 16f;
    public float minY = -6f;
    public float maxY = 0f;

    public float minRestTime = 1f;
    public float maxRestTime = 3f;

    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Vector2 destination;
    private float restTimer;

    void Start()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        ChooseDestination();
    }

    void ChooseDestination()
    {
        destination = new Vector2(
            Random.Range(minX, maxX),
            Random.Range(minY, maxY)
        );
    }

    void Update()
    {
        if (animator.GetBool("isDead"))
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

        if (Vector2.Distance(current, destination) < 0.05f)
        {
            animator.SetBool("isMoving", false);
            restTimer = Random.Range(minRestTime, maxRestTime);
            ChooseDestination();
            return;
        }

        animator.SetBool("isMoving", true);

        if (Mathf.Abs(destination.x - current.x) > 0.01f)
            spriteRenderer.flipX = destination.x < current.x;

        transform.position = Vector2.MoveTowards(
            current,
            destination,
            speed * Time.deltaTime
        );
    }
}
