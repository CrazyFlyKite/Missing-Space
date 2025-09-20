using UnityEngine;

public class Finish : MonoBehaviour
{
    [Min(1)] public int levelDifficulty;
    private GameObject control;

    private void Awake()
    {
        control = GameObject.FindGameObjectWithTag("GameController");
    }

    private void FixedUpdate()
    {
        if (!Game.isActive)
            Destroy(gameObject);

        if (!PlayerPrefs.HasKey("gamescore"))
            PlayerPrefs.SetInt("gamescore", 0);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            control.GetComponent<Game>().ShowEndPanel();

            if (control.GetComponent<Game>().score == control.GetComponent<Game>().maxScore) {
                PlayerPrefs.SetInt("gamescore", PlayerPrefs.GetInt("gamescore") + levelDifficulty);
            }
        }
    }
}
