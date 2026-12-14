using UnityEngine;
using TMPro;

public class ObjectiveHUD : MonoBehaviour
{
    public WolfEncounter encounter;
    public EvidencePickup evidence;

    private TMP_Text objectiveText;

    void Start()
    {
        objectiveText = GetComponent<TMP_Text>();
    }

    void Update()
    {
        if (evidence.Collected)
        {
            objectiveText.text =
                "OBJECTIVE: Return to the farmhouse\nEvidence: 1/1";
        }
        else if (encounter.EncounterCompleted)
        {
            objectiveText.text =
                "OBJECTIVE: Collect the evidence (E)\nEvidence: 0/1";
        }
        else
        {
            objectiveText.text =
                "OBJECTIVE: Investigate the cattle enclosure";
        }
    }
}
