using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class CluePanelController : MonoBehaviour
{
    public GameObject panel;
    public TMP_Text titleText;
    public TMP_Text descriptionText;

    private bool isOpen;
    private int openedFrame;

    void Start()
    {
        panel.SetActive(false);
    }

    public void Show(string title, string description)
    {
        if (isOpen || Time.timeScale == 0f)
            return;

        titleText.text = title;
        descriptionText.text = description;

        isOpen = true;
        openedFrame = Time.frameCount;

        panel.SetActive(true);
        Time.timeScale = 0f;
    }

    void LateUpdate()
    {
        if (!isOpen || Time.frameCount == openedFrame)
            return;

        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            panel.SetActive(false);
            isOpen = false;
            Time.timeScale = 1f;
        }
    }
}
