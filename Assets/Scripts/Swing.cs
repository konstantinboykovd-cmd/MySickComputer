using UnityEngine;

// Slow back-and-forth yaw (hard disk read/write arm).
public class Swing : MonoBehaviour
{
    public float amp = 15f;
    public float freq = 0.5f;
    Quaternion r0;

    void Start()
    {
        r0 = transform.localRotation;
    }

    void Update()
    {
        transform.localRotation = r0 * Quaternion.Euler(0f, Mathf.Sin(Time.time * freq) * amp, 0f);
    }
}
