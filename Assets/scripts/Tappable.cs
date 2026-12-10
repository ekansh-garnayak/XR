using System.Collections;
using UnityEngine;

public class Tappable : MonoBehaviour
{
    public enum TapAction { ChangeColor, Bounce, Spin, SpawnApple }
    public TapAction action;
    public Renderer colorTarget;     // for ChangeColor
    public Transform spawnParent;    // for SpawnApple
    bool busy;

    void Awake()
    {
        if (colorTarget == null) colorTarget = GetComponentInChildren<Renderer>();
    }

    public void OnTapped()
    {
        switch (action)
        {
            case TapAction.ChangeColor:
                colorTarget.material.color = Random.ColorHSV(0f, 1f, 0.6f, 1f, 0.8f, 1f);
                break;
            case TapAction.Bounce:
                if (!busy) StartCoroutine(Bounce());
                break;
            case TapAction.Spin:
                if (!busy) StartCoroutine(Spin());
                break;
            case TapAction.SpawnApple:
                SpawnApple();
                break;
        }
    }

    IEnumerator Bounce()
    {
        busy = true;
        Vector3 start = transform.localPosition;
        for (float t = 0; t < 0.5f; t += Time.deltaTime)
        {
            transform.localPosition = start + Vector3.up * Mathf.Sin(t / 0.5f * Mathf.PI) * 0.15f;
            yield return null;
        }
        transform.localPosition = start;
        busy = false;
    }

    IEnumerator Spin()
    {
        busy = true;
        for (float t = 0; t < 0.8f; t += Time.deltaTime)
        {
            transform.Rotate(0, 450f * Time.deltaTime, 0);
            yield return null;
        }
        busy = false;
    }

    void SpawnApple()
    {
        GameObject apple = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        Destroy(apple.GetComponent<Collider>());
        apple.transform.SetParent(spawnParent, false);
        Vector2 r = Random.insideUnitCircle * 0.2f;
        apple.transform.localPosition = transform.localPosition + new Vector3(r.x, 0.03f, r.y);
        apple.GetComponent<Renderer>().material.color = Color.red;
        StartCoroutine(Pop(apple.transform, 0.05f));
    }

    IEnumerator Pop(Transform t, float size)
    {
        for (float s = 0; s < 0.25f; s += Time.deltaTime)
        {
            if (t == null) yield break;
            t.localScale = Vector3.one * size * (s / 0.25f);
            yield return null;
        }
        if (t != null) t.localScale = Vector3.one * size;
    }
}