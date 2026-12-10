using UnityEngine;
using UnityEngine.EventSystems;
using TMPro; // K‰ytet‰‰n TextMeshPro-komponenttia

public class ButtonTextFloat : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Kohteet")]
    [SerializeField] private TMP_Text buttonText;

    [Header("Kellunta-asetukset")]
    [SerializeField] private float floatAmount = 5f;
    [SerializeField] private float floatSpeed = 6f;
    [SerializeField] private float returnSpeed = 10f;

    private RectTransform textRect;
    private Vector2 originalPos;
    private bool isHovering = false;
    private float hoverTimer = 0f;

    private void Awake()
    {
        // Haetaan lapsiobjektina oleva TMP-teksti automaattisesti, jos sit‰ ei ole vedetty k‰sin
        if (buttonText == null)
        {
            buttonText = GetComponentInChildren<TMP_Text>();
        }

        if (buttonText != null)
        {
            textRect = buttonText.GetComponent<RectTransform>();
            originalPos = textRect.anchoredPosition;
        }
    }

    private void Update()
    {
        if (textRect == null) return;

        if (isHovering)
        {
            // Kasvatetaan ajastinta nollasta, jotta liike l‰htee aina pehme‰sti keskelt‰
            hoverTimer += Time.unscaledDeltaTime * floatSpeed;
            float newY = originalPos.y + Mathf.Sin(hoverTimer) * floatAmount;
            textRect.anchoredPosition = new Vector2(originalPos.x, newY);
        }
        else
        {
            // Palautetaan teksti pehme‰sti alkuper‰iseen kohtaan
            textRect.anchoredPosition = Vector2.Lerp(
                textRect.anchoredPosition,
                originalPos,
                Time.unscaledDeltaTime * returnSpeed
            );
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovering = true;
        hoverTimer = 0f;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovering = false;
    }

    private void OnDisable()
    {
        // Nollataan tila ja sijainti, jos nappi piilotetaan kesken kaiken
        isHovering = false;
        if (textRect != null)
        {
            textRect.anchoredPosition = originalPos;
        }
    }
}
