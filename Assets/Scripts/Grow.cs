using UnityEngine;

// Expanding flat ring that thins out and disappears.
public class Grow : MonoBehaviour
{
    float target = 3f, dur = 0.4f, t;
    Vector3 s0;

    public void Set(float size, float duration)
    {
        target = size;
        dur = duration;
        s0 = transform.localScale;
    }

    void Update()
    {
        t += Time.deltaTime;
        float k = Mathf.Clamp01(t / dur);
        float s = Mathf.Lerp(s0.x, target, Ease.OutCubic(k));
        transform.localScale = new Vector3(s, s0.y * (1f - k) + 0.001f, s);
        if (k >= 1f) Destroy(gameObject);
    }
}
