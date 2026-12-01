using UnityEngine;

public class Debris : MonoBehaviour
{
    public Vector3 vel;
    public float life = 0.6f;
    public float gravity = 14f;
    float t;
    Vector3 s0;
    Vector3 spin;

    void Start()
    {
        s0 = transform.localScale;
        spin = Random.insideUnitSphere * 540f;
    }

    void Update()
    {
        float dt = Time.deltaTime;
        t += dt;
        vel += Vector3.down * gravity * dt;
        transform.position += vel * dt;
        transform.Rotate(spin * dt);
        transform.localScale = s0 * Mathf.Clamp01(1f - t / life);
        if (t >= life) Destroy(gameObject);
    }
}
