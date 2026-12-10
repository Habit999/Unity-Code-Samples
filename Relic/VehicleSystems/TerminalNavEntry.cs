using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public enum TerminalNavEntryType
{
    BackButton,
    ConfirmScan,
    OpenMenu,
    InfoPanel
}

public class TerminalNavEntry : MonoBehaviour
{
    public static event Action<TerminalDocument> OnUpdateDocumentPanel;
    public static event Action<TerminalDocument> OnOpenFocusedDocumentPanel;

    [SerializeField] private TerminalNavEntryType entryType;
    [SerializeField] private TerminalMenus targetMenuGroup;

    private Image entryBackgroundImage;

    [Space(10)]
    [Header("Optional Data")]
    public TerminalDocument Document;

    private void Awake()
    {
        entryBackgroundImage = GetComponent<Image>();
    }

    public void SetSelected(bool isSelected)
    {
        if (entryBackgroundImage != null)
        {
            entryBackgroundImage.color = isSelected ? Terminal.EntrySelectedColor : Terminal.EntryUnselectedColor;
            if(isSelected && entryType == TerminalNavEntryType.InfoPanel)
            {
                OnUpdateDocumentPanel?.Invoke(Document);
            }
        }
    }

    public void ConfirmSelected()
    {
        switch(entryType)
        {
            case TerminalNavEntryType.BackButton:
                Terminal.Instance.ChangeState(TerminalMenus.Home);
                break;
            case TerminalNavEntryType.ConfirmScan:
                Terminal.Instance.StartRadarScan();
                break;
            case TerminalNavEntryType.OpenMenu:
                Terminal.Instance.ChangeState(targetMenuGroup);
                break;
            case TerminalNavEntryType.InfoPanel:
                OnOpenFocusedDocumentPanel?.Invoke(Document);
                break;
            default:
                break;
        }
    }
}
