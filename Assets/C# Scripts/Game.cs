using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class Game : MonoBehaviour
{
    [Header("General")]

    public float time = 0;
    public int score = 0;
    public int maxScore;

    [Header("Canvas objects")]

    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timeText;
    public GameObject panel;
    public GameObject canvas;
    public PausePanel pausePanel;

    [Header("Prefabs")]

    public TextMeshProUGUI scoreTextPrefab;
    public TextMeshProUGUI timeTextPrefab;

    [Header("Camera Settings")]

    public Transform cameraTransform;

    [Header("Other")]

    public List<GameObject> destroyOnPanel;

    public static bool isActive = true;

    private void Awake()
    {
        if (!PlayerPrefs.HasKey("cameraX"))
            PlayerPrefs.SetFloat("cameraX", 0);

        if (!PlayerPrefs.HasKey("cameraY"))
            PlayerPrefs.SetFloat("cameraY", 0);
    }

    private void Start()
    {
        StartCoroutine(TimeController());
        cameraTransform.position = new Vector3(PlayerPrefs.GetFloat("cameraX"), PlayerPrefs.GetFloat("cameraY"), -10);
    }

    private void Update()
    {   
        if (Input.GetKeyDown(KeyCode.C) && Input.GetKeyDown(KeyCode.P))
        {
            PlayerPrefs.DeleteAll();
            Debug.Log("PlayerPrefs is clean!");
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (pausePanel.panel)
            {
                pausePanel.panelOff();
            }
            else
            {
                pausePanel.panelOn();
            }
        }

        if (Input.GetKeyDown(KeyCode.M))
        {
            ScreenChanger(0);
        }

        if (Input.GetKeyDown(KeyCode.Q))
        {
            Application.Quit();
        }
    }

    private IEnumerator TimeController()
    {
        if (isActive)
        {
            yield return new WaitForSeconds(1f);
            time++;
            timeText.text = time.ToString();
            StartCoroutine(TimeController());
        }
    }

    public void ResetGame()
    {
        PlayerPrefs.SetFloat("cameraX", cameraTransform.position.x);
        PlayerPrefs.SetFloat("cameraY", cameraTransform.position.y);

        time = 0;
        score = 0;
        timeText.text = time.ToString();
        scoreText.text = score.ToString();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void AddCoin(int count)
    {
        score += count;
        scoreText.text = score.ToString();
    }

    public void ShowEndPanel()
    {
        isActive = false;

        Instantiate(panel, canvas.transform);
        scoreTextPrefab.text = "Score: " + score.ToString() + "/" + maxScore.ToString();
        timeTextPrefab.text = "Time: " + time.ToString() + " sec";
        Instantiate(timeTextPrefab, canvas.transform);
        Instantiate(scoreTextPrefab, canvas.transform);

        foreach (GameObject obj in destroyOnPanel)
            Destroy(obj);
    }

    public void LevelsChanger(int level)
    {
        PlayerPrefs.SetFloat("cameraX", 0f);
        PlayerPrefs.SetFloat("cameraY", 0f);
        isActive = true;
        Time.timeScale = 1;
        SceneManager.LoadScene(level);
    }

    public static void ScreenChanger(int number)
    {
        SceneManager.LoadScene(number);
    }
}
