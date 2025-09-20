using UnityEngine;

public class VerticalPlatformMove : MonoBehaviour
{
    [Header("General")]
    public float speed;
    [Header("Coords")]
    public float startPosition;
    public float endPosition;
    private bool moveTrue;

    private void Update()
    {
        if (transform.position.y > endPosition)
            moveTrue = false;
        else if (transform.position.y < startPosition)
            moveTrue = true;

        if (moveTrue)
            transform.position = new Vector3(transform.position.x, transform.position.y + speed * Time.deltaTime);
        else
            transform.position = new Vector3(transform.position.x, transform.position.y - speed * Time.deltaTime);
    }
}
