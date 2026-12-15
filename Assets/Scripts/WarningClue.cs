using UnityEngine;
using UnityEngine.InputSystem;

public class WarningClue : MonoBehaviour
{
    public bool Collected { get; private set; }

    public string hint;

    public CluePanelController cluePanel;

    [TextArea(3, 8)]
    public string story;

    private bool playerNearby;

    void Update()
    {
        if (Collected || Time.timeScale == 0f)
            return;

        if (playerNearby &&
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            Collected = true;
            GetComponent<SpriteRenderer>().enabled = false;

            Debug.Log("Warning clue collected");

            if (cluePanel != null)
                cluePanel.Show("INVESTIGATION NOTE", story);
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

