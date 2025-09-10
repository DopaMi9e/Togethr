using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class BackgroundScaler : MonoBehaviour
{
    private RectTransform rectTransform;
    private Image image;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        image = GetComponent<Image>();
        AdjustBackground();
    }

    void AdjustBackground()
    {
        float screenRatio = (float)Screen.width / (float)Screen.height;
        float imageRatio = (float)image.sprite.bounds.size.x / (float)image.sprite.bounds.size.y;

        if (screenRatio >= imageRatio)
        {
            // Screen is wider → match height
            rectTransform.sizeDelta = new Vector2(screenRatio / imageRatio * rectTransform.sizeDelta.x, rectTransform.sizeDelta.y);
        }
        else
        {
            // Screen is taller → match width
            rectTransform.sizeDelta = new Vector2(rectTransform.sizeDelta.x, imageRatio / screenRatio * rectTransform.sizeDelta.y);
        }
    }

    void Update()
    {
        // Optional: check on every frame if screen size changes
        AdjustBackground();
    }
}
