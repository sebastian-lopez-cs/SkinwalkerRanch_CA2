using UnityEngine;

public class NightEnemyMovement : MonoBehaviour
{
    public Transform player;
    public NightInvestigation investigation;
    public GameManager gameManager;

    public float patrolSpeed = 2f;
    public float chaseSpeed = 3.5f;
    public float detectionRange = 4f;
    public float catchDistance = 0.9f;
    public float warningTime = 0.5f;

    private int currentPoint;
    private float dangerTimer;
    private SpriteRenderer sprite;
    private Color originalColor;

    private Vector2[] patrolPoints =
    {
        new Vector2(16f, -12f),
        new Vector2(16f, -19f),
        new Vector2(8f, -19f),
        new Vector2(8f, -12f)
    };

    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        originalColor = sprite.color;

        if (player == null || investigation == null ||
            gameManager == null)
        {
            Debug.LogError("Assign NightEnemy references.");
            enabled = false;
        }
    }

    void Update()
    {
        if (Time.timeScale == 0f ||
            !investigation.BarnCollected)
            return;

        Vector2 current = transform.position;
        float distance = Vector2.Distance(
            current, player.position
        );

        bool insideField =
            player.position.x >= 4f &&
            player.position.x <= 18f &&
            player.position.y >= -21f &&
            player.position.y <= -10f;

        if (insideField && distance <= detectionRange)
        {
            transform.position = Vector2.MoveTowards(
                current,
                player.position,
                chaseSpeed * Time.deltaTime
            );
        }
        else
        {
            Vector2 destination = patrolPoints[currentPoint];

            transform.position = Vector2.MoveTowards(
                current,
                destination,
                patrolSpeed * Time.deltaTime
            );

            if (Vector2.Distance(current, destination) < 0.1f)
            {
                currentPoint =
                    (currentPoint + 1) % patrolPoints.Length;
            }
        }

        if (insideField && Vector2.Distance(
            transform.position, player.position) <= catchDistance)
        {
            dangerTimer += Time.deltaTime;

            sprite.color = Color.Lerp(
                Color.red,
                Color.white,
                Mathf.PingPong(Time.time * 12f, 1f)
            );

            if (dangerTimer >= warningTime)
                gameManager.GameOver();
        }
        else
        {
            dangerTimer = 0f;
            sprite.color = originalColor;
        }
    }
}
