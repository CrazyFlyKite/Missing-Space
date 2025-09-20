using UnityEngine;

public class PlatformFall : MonoBehaviour
{
    private new Rigidbody2D rigidbody;
    private Vector2 currentPosition;
    private bool movingBack;

    private void Awake()
    {
        rigidbody = GetComponent<Rigidbody2D>();
        currentPosition = transform.position;
    }

    private void Update()
    {
        if (movingBack)
            transform.position = Vector2.MoveTowards(transform.position, currentPosition, 10f * Time.deltaTime);

        if (transform.position.y == currentPosition.y)
            movingBack = false;
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player") && movingBack == false)
        {
            FallPlatform();
        }
    }

    private void FallPlatform()
    {
        rigidbody.isKinematic = false;
        Invoke("BackPlatform", 3f);
    }

    private void BackPlatform()
    {
        rigidbody.velocity = Vector2.zero;
        rigidbody.isKinematic = true;
        movingBack = true;
    }
}
