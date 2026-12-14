using UnityEngine;
using UnityEngine.InputSystem;

public class EvidencePickup : MonoBehaviour
{
    public WolfEncounter encounter;

    public bool Collected { get; private set; }

    private bool playerNearby;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.enabled = false;
    }

    void Update()
    {
        if (Collected || encounter == null)
            return;

        if (!encounter.EncounterCompleted)
            return;

        spriteRenderer.enabled = true;

        if (Time.timeScale > 0f &&
            playerNearby &&
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            Collected = true;
            spriteRenderer.enabled = false;

            Debug.Log("Evidence collected");
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            playerNearby = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            playerNearby = false;
    }
}
