using UnityEngine;

// Gate on the island edge. Opens after the defense, leads to the next department.
public class ExitDoor : MonoBehaviour
{
    Transform panel;
    Collider panelCol;
    Renderer lampR;
    GameObject beam;
    bool open, used;
    float t;

    public static ExitDoor Create(Transform parent, Vector3 pos, Vector3 outward, Color frame)
    {
        outward.y = 0f;
        var g = new GameObject("ExitDoor");
        g.transform.SetParent(parent, false);
        g.transform.position = pos;
        g.transform.rotation = Quaternion.LookRotation(outward.normalized);
        var d = g.AddComponent<ExitDoor>();
        var fm = Art.Mat(frame, 0.04f);
        var dark = Art.Mat(new Color(0.2f, 0.18f, 0.3f), 0.03f);
        Transform tr = g.transform;

        Art.Box(tr, new Vector3(-1.95f, 2.1f, 0f), new Vector3(0.9f, 4.2f, 1.1f), fm, default(Vector3), true);
        Art.Box(tr, new Vector3(1.95f, 2.1f, 0f), new Vector3(0.9f, 4.2f, 1.1f), fm, default(Vector3), true);
        Art.Box(tr, new Vector3(0f, 4.5f, 0f), new Vector3(4.8f, 0.8f, 1.2f), fm, default(Vector3), true);
        Art.Ball(tr, new Vector3(0f, 5.1f, 0f), new Vector3(2f, 1.4f, 1.1f), fm);
        Art.Ball(tr, new Vector3(-1.95f, 4.5f, 0f), Vector3.one * 1.1f, fm);
        Art.Ball(tr, new Vector3(1.95f, 4.5f, 0f), Vector3.one * 1.1f, fm);

        var p = Art.Box(tr, new Vector3(0f, 2f, 0f), new Vector3(3f, 4f, 0.4f), dark, default(Vector3), true);
        d.panel = p.transform;
        d.panelCol = p.GetComponent<Collider>();
        var lamp = Art.Cyl(d.panel, new Vector3(0f, 0.15f, -0.6f), new Vector3(0.35f, 0.1f, 0.35f), Art.Glow(new Color(1f, 0.3f, 0.35f), 1f), new Vector3(90f, 0f, 0f));
        d.lampR = lamp.GetComponent<Renderer>();
        Art.Box(d.panel, new Vector3(0f, -0.2f, -0.52f), new Vector3(0.6f, 0.05f, 0.08f), Art.Glow(new Color(0.6f, 0.9f, 1f), 0.6f));
        Art.Box(d.panel, new Vector3(0f, -0.3f, -0.52f), new Vector3(0.6f, 0.05f, 0.08f), Art.Glow(new Color(0.6f, 0.9f, 1f), 0.6f));

        // Little bridge and portal behind the gate
        Art.Box(tr, new Vector3(0f, -0.4f, 2.4f), new Vector3(3.6f, 0.8f, 6.6f), fm, default(Vector3), true);
        Art.Box(tr, new Vector3(-1.9f, 1.5f, 3.2f), new Vector3(0.2f, 3f, 5f), fm, default(Vector3), true).GetComponent<Renderer>().enabled = false;
        Art.Box(tr, new Vector3(1.9f, 1.5f, 3.2f), new Vector3(0.2f, 3f, 5f), fm, default(Vector3), true).GetComponent<Renderer>().enabled = false;
        Art.Box(tr, new Vector3(0f, 1.5f, 5.8f), new Vector3(3.6f, 3f, 0.2f), fm, default(Vector3), true).GetComponent<Renderer>().enabled = false;
        var disc = Art.Cyl(tr, new Vector3(0f, 1.7f, 4.6f), new Vector3(2.6f, 0.03f, 2.6f), Art.Glow(new Color(0.5f, 1f, 0.9f), 1f), new Vector3(90f, 0f, 0f));
        disc.AddComponent<Pulse>().amp = 0.05f;
        var ring = new GameObject("Ring").transform;
        ring.SetParent(tr, false);
        ring.localPosition = new Vector3(0f, 1.7f, 4.55f);
        for (int i = 0; i < 12; i++)
        {
            float a = i * Mathf.PI * 2f / 12f;
            Art.Box(ring, new Vector3(Mathf.Cos(a) * 1.45f, Mathf.Sin(a) * 1.45f, 0f), Vector3.one * 0.3f, Art.Glow(i % 2 == 0 ? new Color(0.4f, 1f, 0.6f) : new Color(0.4f, 0.9f, 1f), 1f), new Vector3(0f, 0f, a * Mathf.Rad2Deg + 45f));
        }
        var sp = ring.gameObject.AddComponent<Spinner>();
        sp.axis = Vector3.forward;
        sp.speed = 60f;
        d.beam = Art.Cyl(tr, new Vector3(0f, 25f, 3.5f), new Vector3(0.4f, 22f, 0.4f), Art.Glow(new Color(0.4f, 1f, 0.6f), 1.2f));
        Art.NoShadows(d.beam);
        d.beam.SetActive(false);
        return d;
    }

    public void Open()
    {
        if (open) return;
        open = true;
        t = 0f;
        panelCol.enabled = false;
        lampR.sharedMaterial = Art.Glow(new Color(0.35f, 1f, 0.5f), 1f);
        beam.SetActive(true);
        Sfx.Play("door", 1f, 0f);
        Sfx.Play("portal", 0.6f, 0f);
    }

    void Update()
    {
        if (!open) return;
        t += Time.deltaTime;
        float k = Mathf.Clamp01(t / 1.2f);
        panel.localPosition = new Vector3(0f, Mathf.Lerp(2f, -2.2f, Ease.InOutSine(k)), 0f);
        var p = Player.I;
        if (used || p == null || !p.Alive) return;
        Vector3 local = transform.InverseTransformPoint(p.transform.position);
        if (local.z > 2.2f && Mathf.Abs(local.x) < 2.5f)
        {
            used = true;
            if (Game.I != null) Game.I.NextLevel();
        }
    }
}
