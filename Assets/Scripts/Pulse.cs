using UnityEngine;

public class Pulse : MonoBehaviour
{
    public float amp = 0.1f;
    public float freq = 3f;
    Vector3 s0;
    float ph;

    void Start()
    {
        s0 = transform.localScale;
        ph = Random.value * 6f;
    }

    void Update()
    {
        transform.localScale = s0 * (1f + Mathf.Sin((Time.time + ph) * freq) * amp);
    }
}
