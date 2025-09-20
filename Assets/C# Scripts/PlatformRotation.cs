using UnityEngine;

public class PlatformRotation : MonoBehaviour
{
    public float speed;
    public bool diraction;

    private void FixedUpdate()
    {
        if (diraction)
        {
            Quaternion rot = Quaternion.AngleAxis(speed, Vector3.forward);
            transform.rotation *= rot;
        }
        else
        {
            Quaternion rot = Quaternion.AngleAxis(-speed, Vector3.forward);
            transform.rotation *= rot;
        }
    }
}
