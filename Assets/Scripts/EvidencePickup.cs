using UnityEngine;
using UnityEngine.InputSystem;

public class EvidencePickup : MonoBehaviour
{
    public AudioSource cameraSound;
    public WolfEncounter encounter;
    public CluePanelController cluePanel;

    [TextArea(3, 8)]
    public string story;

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
        if (cameraSound != null)
            cameraSound.Play();

            if (cluePanel != null)
                cluePanel.Show("EVIDENCE DISCOVERED", story);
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


