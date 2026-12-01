using UnityEngine;

// Each title letter bobs and tilts on its own, like hand-drawn animation.
public class LetterWobble : MonoBehaviour
{
    public float phase;
    public float amp = 6f;
    RectTransform rt;
    Vector2 p0;
    Quaternion r0;

    void Start()
    {
        rt = GetComponent<RectTransform>();
        p0 = rt.anchoredPosition;
        r0 = rt.localRotation;
    }

    void Update()
    {
        float t = Time.unscaledTime * 2.4f + phase;
        rt.anchoredPosition = p0 + new Vector2(0f, Mathf.Sin(t) * amp);
        rt.localRotation = r0 * Quaternion.Euler(0f, 0f, Mathf.Sin(t * 0.8f + 1f) * 3f);
    }
}
