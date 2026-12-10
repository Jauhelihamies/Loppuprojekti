using UnityEngine;
using UnityEngine.InputSystem;

public class CustomCursor : MonoBehaviour
{
    [Header("Asetukset")]
    [SerializeField] private Vector3 offset = Vector3.zero;
    [SerializeField] private bool hideSystemCursor = true;

    private RectTransform rectTransform;
    private Canvas parentCanvas;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        parentCanvas = GetComponentInParent<Canvas>();

        if (hideSystemCursor)
        {
            Cursor.visible = false;
        }
    }

    private void Update()
    {
        if (Mouse.current == null || parentCanvas == null) return;

        Vector2 mousePos = Mouse.current.position.ReadValue();

        // Haetaan oikea kamera riippuen Canvaksen tilasta
        Camera cam = parentCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : parentCanvas.worldCamera;

        // Muunnetaan hiiren sijainti suoraan maailman/UI-tasolle (ei välitä ankkureista)
        if (RectTransformUtility.ScreenPointToWorldPointInRectangle(
            parentCanvas.transform as RectTransform,
            mousePos,
            cam,
            out Vector3 worldPoint))
        {
            rectTransform.position = worldPoint + offset;
        }
    }

    private void OnDestroy()
    {
        Cursor.visible = true;
    }
}
