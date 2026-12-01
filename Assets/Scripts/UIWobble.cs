using UnityEngine;

// Gentle cartoon wobble (and optional spin) for UI elements.
public class UIWobble : MonoBehaviour
{
    public float angle = 2f;
    public float speed = 1.6f;
    public float spin;
    Quaternion r0;
    Vector3 s0;
    float ph, a;

    void Start()
    {
        r0 = transform.localRotation;
        s0 = transform.localScale;
        ph = Random.value * 10f;
    }

    void Update()
    {
        float t = Time.unscaledTime + ph;
        a += spin * Time.unscaledDeltaTime;
        transform.localRotation = r0 * Quaternion.Euler(0f, 0f, Mathf.Sin(t * speed) * angle + a);
        transform.localScale = s0 * (1f + Mathf.Sin(t * speed * 1.7f) * 0.02f);
    }
}
