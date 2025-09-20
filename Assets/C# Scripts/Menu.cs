using UnityEngine;
using TMPro;

public class Menu : MonoBehaviour
{
    public TextMeshProUGUI gamescoreText;

    private void Start()
    {
        gamescoreText.text = "Game score: " + PlayerPrefs.GetInt("gamescore");
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            Quit();
        }
    }

    public void Quit()
    {
        Application.Quit();
    }
}
