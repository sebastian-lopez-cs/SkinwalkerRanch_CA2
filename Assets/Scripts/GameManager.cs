using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public WolfMovement wolf;
    public GameObject gameOverPanel;
    public GameObject victoryPanel;
    public EvidencePickup evidence;
    public NightInvestigation nightInvestigation;
    public Transform player;
    public Collider2D farmhouseExit;

    private bool gameEnded;

    void Start()
    {
        Time.timeScale = 1f;
        gameOverPanel.SetActive(false);
        victoryPanel.SetActive(false);
    }

    void Update()
    {
        if (gameEnded || Time.timeScale == 0f)
            return;

        if (wolf != null && wolf.isActiveAndEnabled && wolf.PlayerCaught)
        {
            GameOver();
            return;
        }

        if (farmhouseExit.OverlapPoint(player.position) &&
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (nightInvestigation != null ? nightInvestigation.AllCollected : evidence != null && evidence.Collected)
                Victory();
            else
                Debug.Log("Evidence required");
        }
    }

    public void GameOver()
    {
        gameEnded = true;
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Victory()
    {
        gameEnded = true;
        victoryPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Retry()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    public void NextCase()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Case02_TheLights");
    }

    public void ReturnToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}




