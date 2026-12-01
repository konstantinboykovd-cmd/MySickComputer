using UnityEngine;

// The computer's face on the monitor (with optional glitching).
public class ScreenFace : MonoBehaviour
{
    public Material mat;
    public Light glow;
    public bool glitch;
    Art.Face face;
    float t;

    public void Set(Art.Face f)
    {
        face = f;
        Apply(f);
        if (mat != null) mat.SetTextureOffset("_MainTex", Vector2.zero);
    }

    void Apply(Art.Face f)
    {
        if (mat == null) return;
        mat.SetTexture("_MainTex", Art.GetFace(f));
        if (glow != null) glow.color = Art.FaceColor(f);
    }

    void Update()
    {
        if (!glitch || mat == null) return;
        t -= Time.deltaTime;
        if (t <= 0f)
        {
            t = Random.Range(0.06f, 0.35f);
            bool noise = Random.value < 0.22f;
            Apply(noise ? Art.Face.Noise : face);
            mat.SetTextureOffset("_MainTex", new Vector2(noise ? 0f : Random.Range(-0.05f, 0.05f), 0f));
        }
    }
}
