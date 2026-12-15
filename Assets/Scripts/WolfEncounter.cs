using UnityEngine;
using System.Collections;

public class WolfEncounter : MonoBehaviour
{
    public AudioSource growlSound;
    public WolfMovement wolf;
    public CalfMovement calf;
    public WarningClue warning;

    public float attackSpeed = 3f;
    public float attackDistance = 0.9f;

    private bool encounterStarted;

    public bool EncounterCompleted { get; private set; }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || encounterStarted)
            return;

        if (wolf == null || calf == null)
        {
            Debug.LogError("Assign the wolf and calf.");
            return;
        }

        if (warning != null && !warning.Collected)
            return;

        encounterStarted = true;
        StartCoroutine(PlayEncounter());
    }

    IEnumerator PlayEncounter()
    {
        Animator wolfAnimator = wolf.GetComponent<Animator>();
        Animator calfAnimator = calf.GetComponent<Animator>();

        SpriteRenderer wolfSprite =
            wolf.GetComponent<SpriteRenderer>();

        wolf.enabled = false;
        wolfAnimator.SetBool("isMoving", true);

        while (Vector2.Distance(
            wolf.transform.position,
            calf.transform.position) > attackDistance)
        {
            Vector3 direction =
                calf.transform.position - wolf.transform.position;

            if (Mathf.Abs(direction.x) > 0.01f)
                wolfSprite.flipX = direction.x < 0;

            wolf.transform.position = Vector3.MoveTowards(
                wolf.transform.position,
                calf.transform.position,
                attackSpeed * Time.deltaTime
            );

            yield return null;
        }

        calf.enabled = false;

        wolfAnimator.SetBool("isMoving", false);
        calfAnimator.SetBool("isMoving", false);

        wolfAnimator.SetBool("isAttacking", true);
        if (growlSound != null)
            growlSound.Play();
        calfAnimator.SetBool("isDead", true);

        EncounterCompleted = true;

        wolfAnimator.SetBool("hasKilled", true);

        yield return new WaitForSeconds(1.5f);

        wolfAnimator.SetBool("isAttacking", false);

        wolf.enabled = true;
    }
}



