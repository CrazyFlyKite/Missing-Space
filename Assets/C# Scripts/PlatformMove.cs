using UnityEngine;

public class PlatformMove : MonoBehaviour
{
    [Header("General")]
    public float speed;
    [Header("Coords")]
    public float startPosition;
    public float endPosition;
    private bool moveTrue;

    private void Update()
    {
        if (transform.position.x > endPosition)
            moveTrue = false;
        else if (transform.position.x < startPosition)
            moveTrue = true;

        if (moveTrue)
            transform.position = new Vector3(transform.position.x + speed * Time.deltaTime, transform.position.y);
        else
            transform.position = new Vector3(transform.position.x - speed * Time.deltaTime, transform.position.y);
    }
}
