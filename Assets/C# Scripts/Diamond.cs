using UnityEngine;

public class Diamond : MonoBehaviour
{
    public new GameObject audio;

    private void OnTriggerEnter2D(Collider2D other)
    {
        Instantiate(audio, transform.position, Quaternion.identity);
        PlayerPrefs.SetInt("gamescore", PlayerPrefs.GetInt("gamescore") + 1);
        Destroy(gameObject);
    }
}
