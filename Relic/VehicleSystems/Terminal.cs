using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public enum TerminalMenus
{
    Home,
    Scanner,
    Documents
}

public class Terminal : Clickable
{
    public static Terminal Instance { get; private set; }

    private TerminalMenus currentState = TerminalMenus.Home;

    [SerializeField] private GameObject terminalCanvas;
    [SerializeField] private GameObject terminalCam;

    private bool isFocused = false;
    [Space(10)]
    [Header("Nav Entry Shared Data")]
    [SerializeField] private Color entrySelectedColor;
    [SerializeField] private Color entryUnselectedColor;
    public static Color EntrySelectedColor { get; private set; }
    public static Color EntryUnselectedColor { get; private set; }

    [Space(10)]
    [Header("Menus")]
    [SerializeField] private TerminalNavMenu homeNav;
    [SerializeField] private TerminalNavMenu scannerNav;
    [SerializeField] private TerminalNavMenu documentsNav;

    [Space(10)]
    [Header("Radar Scan")]
    [SerializeField] private Image terminalRadarImage;
    [SerializeField] private Sprite[] radarDetectedSprites;
    [SerializeField] private float scanDuration = 1f;
    [SerializeField] private RadarData[] radarData;

    [Space(10)]
    [Header("SFX")]
    [SerializeField] private AudioClip scanConfirmAudioClip;
    private int scanConfirmAudioSourceID;
    [SerializeField] private AudioClip radarScanAudioClip;
    private int radarScanAudioSourceID;
    [SerializeField] private AudioClip navigateAudioClip;
    private int navigateAudioSourceID;
    [SerializeField] private AudioClip selectAudioClip;
    private int selectAudioSourceID;

    private Sprite defaultRadarSprite;
    private bool isScanning = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
        }

        EntrySelectedColor = entrySelectedColor;
        EntryUnselectedColor = entryUnselectedColor;
        ChangeState(TerminalMenus.Home);

        if (terminalRadarImage != null)
        {
            defaultRadarSprite = terminalRadarImage.sprite;
        }
    }

    protected override void Start()
    {
        base.Start();
        scannerNav.gameObject.SetActive(false);
        documentsNav.gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        InputManager.OnKeyUp -= NavUp;
        InputManager.OnKeyDown -= NavDown;
        InputManager.OnSelect -= NavSelect;
    }

    public override void Click()
    {
        if (!isClickable)
            return;

        if (!isFocused)
        {
            CameraController.Instance.FocusCamera(terminalCam);
            terminalCanvas.SetActive(true);
            isFocused = true;

            InputManager.OnKeyUp += NavUp;
            InputManager.OnKeyDown += NavDown;
            InputManager.OnSelect += NavSelect;
        }
    }

    public void LeaveTerminal()
    {
        CameraController.Instance.UnfocusCamera();
        terminalCanvas.SetActive(false);
        isFocused = false;

        InputManager.OnKeyUp -= NavUp;
        InputManager.OnKeyDown -= NavDown;
        InputManager.OnSelect -= NavSelect;
    }

    private void Update()
    {
        if(isFocused) TerminalBehaviour();
    }

    public void ChangeState(TerminalMenus newState)
    {
        currentState = newState;
        homeNav.gameObject.SetActive(currentState == TerminalMenus.Home);
        scannerNav.gameObject.SetActive(currentState == TerminalMenus.Scanner);
        documentsNav.gameObject.SetActive(currentState == TerminalMenus.Documents);
    }

    private void TerminalBehaviour()
    {
        switch (currentState)
        {
            default:
                break;
        }
    }

    #region Radar
    public void StartRadarScan()
    {
        if (!isScanning)
        {
            isScanning = true;
            StartCoroutine(DocumentFoundTiming());
            if (radarScanAudioSourceID != -1)
            {
                SoundFXManager.Instance.StopSoundFX(radarScanAudioSourceID);
                radarScanAudioSourceID = -1;
            }
            radarScanAudioSourceID = SoundFXManager.Instance.PlaySoundFX(radarScanAudioClip, transform.position, 1, true);
            print("Scanning");
        }
    }

    private IEnumerator DocumentFoundTiming()
    {
        TerminalDocument foundDocument = CheckForDocument();
        if (foundDocument != null)
        {
            if (scanConfirmAudioSourceID != -1)
            {
                SoundFXManager.Instance.StopSoundFX(scanConfirmAudioSourceID);
                scanConfirmAudioSourceID = -1;
            }
            scanConfirmAudioSourceID = SoundFXManager.Instance.PlaySoundFX(scanConfirmAudioClip, transform.position, 1, true);

            int randomSpriteIndex = Random.Range(0, radarDetectedSprites.Length);
            terminalRadarImage.sprite = radarDetectedSprites[randomSpriteIndex];
        }
        else
        {
            // Scan failed sound here
        }
        yield return new WaitForSeconds(scanDuration);

        terminalRadarImage.sprite = defaultRadarSprite;
        isScanning = false;
    }

    private TerminalDocument CheckForDocument()
    {
        foreach (RadarData data in radarData)
        {
            if (!data.isDiscovered && ProgressionManager.CurrentDistance >= data.discoverRangeMin && ProgressionManager.CurrentDistance <= data.discoverRangeMax)
            {
                documentsNav.EnableDiscoveredDocument(data.document);
                scannerNav.SendFoundMessage(data.document.Title);
                data.isDiscovered = true;
                return data.document;
            }
        }
        return null;
    }
    #endregion

    #region Navigation
    public void BackHome()
    {
        ChangeState(TerminalMenus.Home);
    }

    public void GoToScanner()
    {
        ChangeState(TerminalMenus.Scanner);
    }

    public void GoToDocuments()
    {
        ChangeState(TerminalMenus.Documents);
    }

    private void NavUp()
    {
        if(currentState == TerminalMenus.Home)
        {
            homeNav.MoveSelectionUp();
        }
        else if(currentState == TerminalMenus.Scanner)
        {
            scannerNav.MoveSelectionUp();
        }
        else if(currentState == TerminalMenus.Documents)
        {
            documentsNav.MoveSelectionUp();
        }

        if(navigateAudioSourceID != -1)
        {
            SoundFXManager.Instance.StopSoundFX(navigateAudioSourceID);
            navigateAudioSourceID = -1;
        }
        SoundFXManager.Instance.PlaySoundFX(navigateAudioClip, transform.position, 1, true);
    }

    private void NavDown()
    {
        if (currentState == TerminalMenus.Home)
        {
            homeNav.MoveSelectionDown();
        }
        else if (currentState == TerminalMenus.Scanner)
        {
            scannerNav.MoveSelectionDown();
        }
        else if (currentState == TerminalMenus.Documents)
        {
            documentsNav.MoveSelectionDown();
        }

        if (navigateAudioSourceID != -1)
        {
            SoundFXManager.Instance.StopSoundFX(navigateAudioSourceID);
            navigateAudioSourceID = -1;
        }
        navigateAudioSourceID = SoundFXManager.Instance.PlaySoundFX(navigateAudioClip, transform.position, 1, true);
    }

    private void NavSelect()
    {
        if (currentState == TerminalMenus.Home)
        {
            homeNav.ConfirmSelection();
        }
        else if (currentState == TerminalMenus.Scanner)
        {
            scannerNav.ConfirmSelection();
        }
        else if (currentState == TerminalMenus.Documents)
        {
            documentsNav.ConfirmSelection();
        }

        if (selectAudioSourceID != -1)
        {
            SoundFXManager.Instance.StopSoundFX(selectAudioSourceID);
            selectAudioSourceID = -1;
        }
        selectAudioSourceID = SoundFXManager.Instance.PlaySoundFX(selectAudioClip, transform.position, 1, true);
    }
    #endregion
}

[System.Serializable]
public class RadarData
{
    public float discoverRangeMin;
    public float discoverRangeMax;
    public TerminalDocument document;
    public bool isDiscovered = false;
}
