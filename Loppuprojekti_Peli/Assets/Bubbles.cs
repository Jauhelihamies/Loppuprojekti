using UnityEngine;

public class BubbleFloat : MonoBehaviour
{
    [Header("Liike")]
    [SerializeField] private float speed = 50f;
    [SerializeField] private float swayAmount = 15f;
    [SerializeField] private float swaySpeed = 2f;

    [Header("Kierto (Loop)")]
    [SerializeField] private float resetY = 600f;
    [SerializeField] private float startY = -600f;

    private RectTransform rectTransform;
    private float startX;
    private float randomOffset;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        startX = rectTransform.anchoredPosition.x;
        // Satunnainen vaihe-ero, jotta kuplat eivät huoju täysin samaan tahtiin
        randomOffset = Random.Range(0f, 10f);
    }

    private void Update()
    {
        Vector2 pos = rectTransform.anchoredPosition;

        // Liikutaan ylöspäin
        pos.y += speed * Time.deltaTime;

        // Kevyt sivuttaishuojunta (siniaalto)
        pos.x = startX + Mathf.Sin((Time.time + randomOffset) * swaySpeed) * swayAmount;

        // Palautetaan kupla alas, kun se menee ruudun yläreunan yli
        if (pos.y > resetY)
        {
            pos.y = startY;
        }

        rectTransform.anchoredPosition = pos;
    }
}
