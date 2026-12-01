using UnityEngine;

public class Bobber : MonoBehaviour
{
    public float amp = 0.2f;
    public float freq = 1f;
    Vector3 p0;
    float ph;

    void Start()
    {
        p0 = transform.localPosition;
        ph = Random.value * 10f;
    }

    void Update()
    {
        transform.localPosition = p0 + Vector3.up * Mathf.Sin((Time.time + ph) * freq) * amp;
    }
}
