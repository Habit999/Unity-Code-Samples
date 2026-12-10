using UnityEngine;

public class MissionNote : HoverAndClickable
{
    [SerializeField] private GameObject messageUI;

    private bool isOpen;

    public override void Click()
    {
        if (!isOpen)
        {
            ShowMessage();
            isOpen = true;
        }   
    }

    private void ShowMessage()
    {
        messageUI.SetActive(true);
    }

    public void HideMessage()
    {
        messageUI.SetActive(false);
        isOpen = false;
    }
}
