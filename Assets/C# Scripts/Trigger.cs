using UnityEngine;

public class Trigger : MonoBehaviour
{
    public static bool isGrounded;
    public GameObject player;
    private GameObject game;

    private void Awake()
    {
        game = GameObject.FindGameObjectWithTag("GameController");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        isGrounded = true;

        if (other.CompareTag("Respawn"))
            game.GetComponent<Game>().ResetGame();

        if (other.CompareTag("Finish"))
            game.GetComponent<Game>().ShowEndPanel();

        if (other.CompareTag("Tiles"))
            player.transform.parent = other.transform;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        isGrounded = true;

        if (other.CompareTag("Respawn"))
        {
            game.GetComponent<Game>().ResetGame();
        }

        if (other.CompareTag("Finish"))
        {
            game.GetComponent<Game>().ShowEndPanel();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        isGrounded = false;

        if (other.CompareTag("Tiles"))
            player.transform.parent = null;
    }
}
