using UnityEngine;

public class Coin : MonoBehaviour
{
    public int count = 1;
    public new GameObject audio;
    private GameObject game;
    public GameObject particle;

    private void Awake()
    {
        game = GameObject.FindGameObjectWithTag("GameController");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Instantiate(particle, transform.position, Quaternion.identity);
            game.GetComponent<Game>().AddCoin(count);
            Instantiate(audio, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }
}
