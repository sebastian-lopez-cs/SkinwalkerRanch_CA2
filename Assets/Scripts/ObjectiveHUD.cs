using UnityEngine;
using TMPro;

public class ObjectiveHUD : MonoBehaviour
{
    public WolfEncounter encounter;
    public EvidencePickup evidence;
    public WarningClue warning;

    private TMP_Text objectiveText;

    void Start()
    {
        objectiveText = GetComponent<TMP_Text>();
    }

    void Update()
    {
        bool warningCollected = warning != null && warning.Collected;
        bool evidenceCollected = evidence != null && evidence.Collected;

        if (warning != null && !warningCollected)
        {
            objectiveText.text =
                "OBJECTIVE: Investigate the northwest barn (E)\nClues: 0/2";
        }
        else if (evidenceCollected)
        {
            objectiveText.text =
                "OBJECTIVE: Return to the southwest farmhouse (E)\nClues: 2/2";
        }
        else if (encounter != null && encounter.EncounterCompleted)
        {
            objectiveText.text =
                "OBJECTIVE: Collect the evidence photo (E)\nClues: 1/2";
        }
        else
        {
            objectiveText.text =
                "OBJECTIVE: Go to the northeast cattle enclosure\n" +
                "Crouch using SHIFT or C\nClues: 1/2";
        }
    }
}

