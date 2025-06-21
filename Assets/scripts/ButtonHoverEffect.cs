using UnityEngine;
using UnityEngine.EventSystems;

public class GameHoverScaleTooltip : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Vector3 hoverScale = new Vector3(1.1f, 1.1f, 1f);
    private Vector3 originalScale;

    void Start()
    {
        originalScale = transform.localScale;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        transform.localScale = hoverScale;

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayHoverSound();
        }
        else
        {
            Debug.LogWarning("SoundManager.Instance is null. Make sure the SoundManager is in the scene.");
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        transform.localScale = originalScale;
    }
}
