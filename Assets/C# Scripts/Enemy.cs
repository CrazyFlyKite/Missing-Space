using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("General")]
    public float speed;
    [Header("Coords")]
    public float startPosition;
    public float endPosition;
    private bool moveTrue;
    private bool facingRight;
    private bool canFlip = true;

    private void Update()
    {
        if (transform.position.x > endPosition)
        {
            moveTrue = false;
            if (canFlip)
            {
                canFlip = false;
                Flip();
                StartCoroutine(Fliper());
            }
        }
        else if (transform.position.x < startPosition)
        {
            moveTrue = true;
            if (canFlip)
            {
                canFlip = false;
                Flip();
                StartCoroutine(Fliper());
            }
        }
        if (moveTrue)
        {
            transform.position = new Vector3(transform.position.x + speed * Time.deltaTime, transform.position.y);
        }
        else
        {
            transform.position = new Vector3(transform.position.x - speed * Time.deltaTime, transform.position.y);
        }
    }

    private void Flip()
    {
        facingRight = !facingRight;
        Vector3 Scaler = transform.localScale;
        Scaler.x *= -1;
        transform.localScale = Scaler;
    }

    IEnumerator Fliper()
    {
        yield return new WaitForSeconds(0.1f);
        canFlip = true;
    }
}
