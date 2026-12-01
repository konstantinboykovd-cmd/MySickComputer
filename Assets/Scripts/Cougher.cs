using System.Collections;
using UnityEngine;

// Makes the sick computer cough, shake and bounce.
public class Cougher : MonoBehaviour
{
    public bool auto;
    Transform monitor, tower, smoke;
    Vector3 m0, t0;
    float next = 2.5f;

    public void Setup(Transform m, Transform tw, Transform s)
    {
        monitor = m; tower = tw; smoke = s;
        m0 = m.localPosition; t0 = tw.localPosition;
    }

    void Update()
    {
        if (!auto) return;
        next -= Time.deltaTime;
        if (next <= 0f)
        {
            next = Random.Range(4f, 7f);
            Cough();
        }
    }

    public void Cough() { StartCoroutine(CoughR()); }
    public void Shake(float d) { StartCoroutine(ShakeR(d, 0.025f)); }
    public void Bounce() { StartCoroutine(BounceR()); }

    IEnumerator CoughR()
    {
        Sfx.Play("cough", 0.8f, 0.1f);
        for (int i = 0; i < 4; i++) Fx.Smoke(smoke.position);
        yield return ShakeR(0.5f, 0.03f);
    }

    IEnumerator ShakeR(float d, float a)
    {
        for (float e = 0f; e < d; e += Time.deltaTime)
        {
            float k = a * (1f - e / d);
            monitor.localPosition = m0 + Random.insideUnitSphere * k;
            tower.localPosition = t0 + Random.insideUnitSphere * k;
            yield return null;
        }
        monitor.localPosition = m0;
        tower.localPosition = t0;
    }

    IEnumerator BounceR()
    {
        for (float e = 0f; e < 0.5f; e += Time.deltaTime)
        {
            float k = e / 0.5f;
            float s = 1f + Mathf.Sin(k * Mathf.PI * 2f) * 0.12f * (1f - k);
            monitor.localScale = new Vector3(2f - s, s, 2f - s);
            yield return null;
        }
        monitor.localScale = Vector3.one;
    }
}
