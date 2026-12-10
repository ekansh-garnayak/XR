using TMPro;
using UnityEngine;

public class DioramaUI : MonoBehaviour
{
    public TMP_Text tapText;
    public TMP_Text statusText;
    public Transform spawnedContainer;
    int taps;

    void Start() { Refresh(); SetLost(); }

    public void AddTap() { taps++; Refresh(); }

    public void SetFound()
    {
        if (statusText == null) return;
        statusText.text = "Target found";
        statusText.color = Color.green;
    }

    public void SetLost()
    {
        if (statusText == null) return;
        statusText.text = "Target lost";
        statusText.color = Color.red;
    }

    public void ResetScene()
    {
        taps = 0;
        Refresh();
        if (spawnedContainer == null) return;
        foreach (Transform child in spawnedContainer) Destroy(child.gameObject);
    }

    void Refresh()
    {
        if (tapText != null) tapText.text = "Taps: " + taps;
    }
}