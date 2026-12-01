using UnityEngine;

public class Smoke : MonoBehaviour
{
    float t, life;
    Vector3 drift;

    void Start()
    {
        life = Random.Range(1.2f, 1.8f);
        drift = new Vector3(Random.Range(-0.15f, 0.15f), Random.Range(0.4f, 0.7f), Random.Range(-0.15f, 0.15f));
    }

    void Update()
    {
        t += Time.deltaTime;
        transform.position += drift * Time.deltaTime;
        float k = t / life;
        float s = Mathf.Sin(Mathf.Clamp01(k) * Mathf.PI) * 0.32f + 0.02f;
        transform.localScale = Vector3.one * s;
        if (t >= life) Destroy(gameObject);
    }
}
