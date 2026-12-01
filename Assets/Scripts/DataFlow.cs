using UnityEngine;

// Glowing data packet sliding along a line and wrapping around.
public class DataFlow : MonoBehaviour
{
    public Vector3 dir = Vector3.forward;
    public float speed = 8f;
    public float length = 50f;
    public float offset;
    Vector3 start;

    void Start()
    {
        start = transform.localPosition;
    }

    void Update()
    {
        offset = (offset + speed * Time.deltaTime) % length;
        transform.localPosition = start + dir * offset;
    }
}
