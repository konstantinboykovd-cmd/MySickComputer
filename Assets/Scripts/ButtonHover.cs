using UnityEngine;
using UnityEngine.EventSystems;

// Cartoon button: grows and wiggles under the mouse.
public class ButtonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    bool over;
    Quaternion r0;
    bool init;
    float t;

    void Init() { if (!init) { init = true; r0 = transform.localRotation; } }
    public void OnPointerEnter(PointerEventData e) { Init(); over = true; t = 0f; Sfx.Play("click", 0.25f, 0.1f); }
    public void OnPointerExit(PointerEventData e) { over = false; }

    void OnDisable()
    {
        over = false;
        transform.localScale = Vector3.one;
        if (init) transform.localRotation = r0;
    }

    void Update()
    {
        Init();
        t += Time.unscaledDeltaTime;
        float target = over ? 1.08f : 1f;
        float s = Mathf.Lerp(transform.localScale.x, target, 1f - Mathf.Exp(-14f * Time.unscaledDeltaTime));
        transform.localScale = Vector3.one * s;
        float wig = over ? Mathf.Sin(t * 18f) * 4f * Mathf.Exp(-t * 3f) : 0f;
        transform.localRotation = r0 * Quaternion.Euler(0f, 0f, wig);
    }
}
