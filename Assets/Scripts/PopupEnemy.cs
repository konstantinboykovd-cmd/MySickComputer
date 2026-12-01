using UnityEngine;

// Floating pop-up window that throws ads onto your screen.
public class PopupEnemy : Enemy
{
    float t, adCd = 1.5f;
    Vector3 vel;

    public override Vector3 Center { get { return transform.position; } }
    protected override void Idle() { }

    protected override void Tick(Player p)
    {
        float dt = Time.deltaTime;
        t += dt;
        Vector3 pp = p.transform.position;
        Vector3 rel = transform.position - pp;
        rel.y = 0f;
        if (rel.sqrMagnitude < 0.01f) rel = Vector3.forward;
        Vector3 target = pp + rel.normalized * 7f;
        target.y = pp.y + 2.6f + Mathf.Sin(t * 1.7f) * 0.35f;
        if (LevelRun.Current != null) target = LevelRun.Current.Clamp(target);
        vel = Vector3.Lerp(vel, Vector3.ClampMagnitude((target - transform.position) * 1.2f, 3.5f), 1f - Mathf.Exp(-3f * dt));
        transform.position += vel * dt;
        Vector3 look = pp + Vector3.up * 1.4f - transform.position;
        look.y *= 0.3f;
        if (look.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(look), 1f - Mathf.Exp(-5f * dt));
        adCd -= dt;
        if (adCd <= 0f)
        {
            adCd = Random.Range(3.5f, 5f);
            if (rel.magnitude < 30f && Game.I != null)
            {
                Game.I.ui.ShowAd();
                Sfx.Play("popup", 0.7f);
                if (model != null) model.localScale = Vector3.one * 1.25f;
            }
        }
        if (model != null) model.localScale = Vector3.Lerp(model.localScale, Vector3.one, 1f - Mathf.Exp(-8f * dt));
    }
}
