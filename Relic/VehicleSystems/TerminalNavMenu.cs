using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TerminalNavMenu : MonoBehaviour
{
    [SerializeField] private Transform menuContent;
    private TerminalNavEntry[] menuEntries;

    [Space(10)]
    [Header("Optional Data")]
    [SerializeField] private TextMeshProUGUI scannerDiscoveryText;
    [SerializeField] private float discoveryMessageDuration = 3f;
    [SerializeField] private TextMeshProUGUI documentPanelTitle;
    [SerializeField] private Image documentPanelImage;
    [SerializeField] private TextMeshProUGUI documentPanelInfo;
    [Space(10)]
    [SerializeField] private GameObject focusedDocumentPanel;
    [SerializeField] private ScrollRect focusedDocumentScrollRect;
    [SerializeField] private float scrollSpeed = 0.1f;
    [SerializeField] private TextMeshProUGUI focusedDocumentPanelTitle;
    [SerializeField] private Image focusedDocumentPanelImage;
    [SerializeField] private TextMeshProUGUI focusedDocumentPanelInfo;
    [Space(10)]
    [SerializeField] private TerminalNavEntry backButton;

    private int currentSelectionIndex = 0;

    private bool passthroughNav = false;

    private void Awake()
    {
        GetMenuEntries();
    }

    private void Start()
    {
        if(menuEntries.Length > 0)
        {
            menuEntries[currentSelectionIndex].SetSelected(true);
        }

        if(focusedDocumentPanel != null && focusedDocumentPanel.activeSelf)
            focusedDocumentPanel.SetActive(false);
    }

    private void OnEnable()
    {
        menuEntries[currentSelectionIndex].SetSelected(false);
        currentSelectionIndex = 0;
        menuEntries[currentSelectionIndex].SetSelected(true);
        TerminalNavEntry.OnUpdateDocumentPanel += UpdateDocumentPanel;
        TerminalNavEntry.OnOpenFocusedDocumentPanel += OpenFocusedDocument;
    }

    private void OnDisable()
    {
        TerminalNavEntry.OnUpdateDocumentPanel -= UpdateDocumentPanel;
        TerminalNavEntry.OnOpenFocusedDocumentPanel -= OpenFocusedDocument;
    }

    private void UpdateDocumentPanel(TerminalDocument document)
    {
        documentPanelTitle.text = document.Title;
        documentPanelImage.sprite = document.DocSprite;
        documentPanelInfo.text = document.Info;
    }

    private void OpenFocusedDocument(TerminalDocument document)
    {
        focusedDocumentPanel.SetActive(true);
        focusedDocumentPanelTitle.text = document.Title;
        focusedDocumentPanelImage.sprite = document.DocSprite;
        focusedDocumentPanelInfo.text = document.Info;
        passthroughNav = true;
        focusedDocumentScrollRect.verticalNormalizedPosition = 1f;
    }

    private void GetMenuEntries()
    {
        int backButtonPresent = backButton != null ? 1 : 0;
        menuEntries = new TerminalNavEntry[menuContent.childCount + backButtonPresent];
        for (int i = 0; i < menuContent.childCount; i++)
        {
            TerminalNavEntry newEntry = menuContent.GetChild(i).GetComponent<TerminalNavEntry>();
            if(newEntry != null)
            {
                menuEntries[i] = newEntry;
            }
            else
            {
                // Check for spacers
                newEntry = menuContent.GetChild(i).GetChild(0).GetComponent<TerminalNavEntry>();
                if (newEntry != null)
                {
                    menuEntries[i] = newEntry;
                }
            }
        }
        if(backButton != null)
        {
            menuEntries[menuEntries.Length - 1] = backButton;
        }
    }

    public void MoveSelectionUp()
    {
        if (!passthroughNav)
        {
            menuEntries[currentSelectionIndex].SetSelected(false);
            currentSelectionIndex--;
            for (int i = 0; i < menuEntries.Length; i++)
            {
                if (currentSelectionIndex < 0)
                {
                    currentSelectionIndex = menuEntries.Length - 1;
                }
                if (!menuEntries[currentSelectionIndex].gameObject.activeSelf)
                {
                    currentSelectionIndex--;

                }
                else break;
            }
            menuEntries[currentSelectionIndex].SetSelected(true);
        }
        else
        {
            focusedDocumentScrollRect.verticalNormalizedPosition += scrollSpeed;
        }
    }

    public void MoveSelectionDown()
    {
        if(!passthroughNav)
        {
            menuEntries[currentSelectionIndex].SetSelected(false);
            currentSelectionIndex++;
            for (int i = 0; i < menuEntries.Length; i++)
            {
                if (currentSelectionIndex >= menuEntries.Length)
                {
                    currentSelectionIndex = 0;
                }
                if (!menuEntries[currentSelectionIndex].gameObject.activeSelf)
                {
                    currentSelectionIndex++;

                }
                else break;
            }
            menuEntries[currentSelectionIndex].SetSelected(true);
        }
        else
        {
            focusedDocumentScrollRect.verticalNormalizedPosition -= scrollSpeed;
        }
    }

    public void ConfirmSelection()
    {
        if(!passthroughNav)
        {
            menuEntries[currentSelectionIndex].ConfirmSelected();
        }
        else
        {
            focusedDocumentPanel.SetActive(false);
            passthroughNav = false;
        }
    }

    public void EnableDiscoveredDocument(TerminalDocument document)
    {
        foreach (TerminalNavEntry entry in menuEntries)
        {
            if(entry.Document != null && entry.Document.Title == document.Title)
            {
                entry.gameObject.SetActive(true);
                print(entry.Document.Title + " has been discovered!");
                return;
            }
        }
    }

    public void SendFoundMessage(string message)
    {
        scannerDiscoveryText.gameObject.SetActive(true);
        scannerDiscoveryText.text = $"\"{message}\" found";
        StartCoroutine(FoundMessageTiming());
    }

    private IEnumerator FoundMessageTiming()
    {
        yield return new WaitForSeconds(discoveryMessageDuration);
        scannerDiscoveryText.gameObject.SetActive(false);
    }
}
