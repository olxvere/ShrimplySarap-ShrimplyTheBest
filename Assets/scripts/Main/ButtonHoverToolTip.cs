using UnityEngine;
using UnityEngine.EventSystems;

public class MainMenuHoverTooltip : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public GameObject tooltipText;

    void Start()
    {
        if (tooltipText != null)
        {
            tooltipText.SetActive(false);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (tooltipText != null)
            tooltipText.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (tooltipText != null)
            tooltipText.SetActive(false);
    }
}
