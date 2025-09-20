using UnityEngine;
using TMPro;

public class PausePanel : MonoBehaviour
{
    public GameObject pauseButton;
    public TextMeshProUGUI gamescoreText;
    public bool panel = false;

    public void panelOn()
    {
        Time.timeScale = 0;
        gameObject.SetActive(true);
        pauseButton.SetActive(false);
        panel = true;

        gamescoreText.text = "Game score: " + PlayerPrefs.GetInt("gamescore");
    }

    public void panelOff()
    {
        Time.timeScale = 1;
        gameObject.SetActive(false);
        pauseButton.SetActive(true);
        panel = false;
    }
}
