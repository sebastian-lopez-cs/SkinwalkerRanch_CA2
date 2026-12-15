using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class NightInvestigation : MonoBehaviour
{
    public AudioSource cameraSound;
    public Transform player;
    public Collider2D barnClue;
    public Collider2D fieldClue;
    public TMP_Text objectiveText;
    public CluePanelController cluePanel;

    [TextArea(3, 8)]
    public string barnStory;

    [TextArea(3, 8)]
    public string fieldStory;

    public bool BarnCollected { get; private set; }
    public bool FieldCollected { get; private set; }

    public bool AllCollected
    {
        get { return BarnCollected && FieldCollected; }
    }

    void Start()
    {
        barnClue.gameObject.SetActive(true);
        fieldClue.gameObject.SetActive(false);

        objectiveText.text =
            "OBJECTIVE: Investigate the northwest barn (E)\nClues: 0/2";
    }

    void Update()
    {
        if (Time.timeScale == 0f || Keyboard.current == null)
            return;

        if (!Keyboard.current.eKey.wasPressedThisFrame)
            return;

        if (!BarnCollected &&
            barnClue.OverlapPoint(player.position))
        {
            BarnCollected = true;

            barnClue.gameObject.SetActive(false);
            fieldClue.gameObject.SetActive(true);

            objectiveText.text =
                "OBJECTIVE: Investigate the southeast field (E)\nClues: 1/2";

            Debug.Log("Barn clue collected");

            if (cluePanel != null)
                cluePanel.Show("INVESTIGATION NOTE", barnStory);
        }
        else if (BarnCollected && !FieldCollected &&
                 fieldClue.OverlapPoint(player.position))
        {
            FieldCollected = true;
            fieldClue.gameObject.SetActive(false);

            objectiveText.text =
                "OBJECTIVE: Return to the southwest farmhouse (E)\nClues: 2/2";

            Debug.Log("Field clue collected");
        if (cameraSound != null)
            cameraSound.Play();

            if (cluePanel != null)
                cluePanel.Show("EVIDENCE DISCOVERED", fieldStory);
        }
    }
}



