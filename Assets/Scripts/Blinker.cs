using UnityEngine;

public class Blinker : MonoBehaviour
{
    public Transform[] eyes;
    float next = 2f;
    float t = -1f;

    void Update()
    {
        if (eyes == null) return;
        next -= Time.deltaTime;
        if (next <= 0f)
        {
            next = Random.Range(2f, 4.5f);
            t = 0f;
        }
        if (t < 0f) return;
        t += Time.deltaTime;
        float s = t < 0.16f ? Mathf.Lerp(1f, 0.1f, Mathf.Sin(t / 0.16f * Mathf.PI)) : 1f;
        foreach (var e in eyes)
        {
            if (e == null) continue;
            Vector3 ls = e.localScale;
            e.localScale = new Vector3(ls.x, ls.x * s, ls.z);
        }
        if (t >= 0.16f) t = -1f;
    }
}
