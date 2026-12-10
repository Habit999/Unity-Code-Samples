using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MainMenuButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private Image buttonImage;

    private void Awake()
    {
        buttonImage = GetComponent<Image>();
        buttonImage.enabled = false;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        buttonImage.enabled = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        buttonImage.enabled = false;
    }
}
