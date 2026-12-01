using UnityEngine;

// Quick flash that grows and fades (uses the _Fade property of Flashka/Glow).
public class FlashFade : MonoBehaviour
{
    public Transform target;
    public float size = 1f;
    public float dur = 0.16f;
    float t;
    MaterialPropertyBlock mpb;
    Renderer r;

    void Start()
    {
        mpb = new MaterialPropertyBlock();
        if (target != null) r = target.GetComponent<Renderer>();
    }

    void Update()
    {
        t += Time.deltaTime;
        float k = Mathf.Clamp01(t / dur);
        if (target != null) target.localScale = Vector3.one * size * Mathf.Lerp(0.5f, 1.4f, k);
        if (r != null) { mpb.SetFloat("_Fade", 1f - k); r.SetPropertyBlock(mpb); }
        if (k >= 1f && target != null) { Destroy(target.gameObject); target = null; }
    }
}
