using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class NightInvestigation : MonoBehaviour
{
    public Transform player;
    public Collider2D barnClue;
    public Collider2D fieldClue;
    public TMP_Text objectiveText;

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
            "OBJECTIVE: Investigate the barn\nEvidence: 0/2";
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
                "OBJECTIVE: Investigate the southeast field\nEvidence: 1/2";

            Debug.Log("Barn clue collected");
        }
        else if (BarnCollected && !FieldCollected &&
                 fieldClue.OverlapPoint(player.position))
        {
            FieldCollected = true;
            fieldClue.gameObject.SetActive(false);

            objectiveText.text =
                "OBJECTIVE: Return to the farmhouse\nEvidence: 2/2";

            Debug.Log("Field clue collected");
        }
    }
}
