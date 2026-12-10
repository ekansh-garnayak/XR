using UnityEngine;
using UnityEngine.InputSystem;

public class TapManager : MonoBehaviour
{
    public DioramaUI ui;

    void Update()
    {
        bool pressed = false;
        Vector2 pos = Vector2.zero;

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            pressed = true;
            pos = Mouse.current.position.ReadValue();
        }
        else if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            pressed = true;
            pos = Touchscreen.current.primaryTouch.position.ReadValue();
        }

        if (!pressed) return;

        Ray ray = Camera.main.ScreenPointToRay(pos);
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            Tappable t = hit.collider.GetComponentInParent<Tappable>();
            if (t != null)
            {
                t.OnTapped();
                if (ui != null) ui.AddTap();
            }
        }
    }
}