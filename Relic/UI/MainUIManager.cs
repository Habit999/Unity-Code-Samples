using UnityEngine;

public class MainUIManager : MonoBehaviour
{
    public static MainUIManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else Destroy(gameObject);
    }

    [Header("Interface Buttons")]
    [SerializeField] private GameObject leftSideButton;
    [SerializeField] private GameObject rightSideButton;

    [Header("Pause Menu")]
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameObject pauseMenuContent;
    [SerializeField] private GameObject pauseOptionsContent;
    [SerializeField] private GameObject confirmExitPanel;

    private bool isPaused = false;
    private bool isConfirmingExit = false;

    private void OnEnable()
    {
        pauseMenu.SetActive(false);
        isPaused = false;
        InputManager.OnEscapePressed += TogglePauseGame;
    }

    private void OnDisable()
    {
        InputManager.OnEscapePressed -= TogglePauseGame;
    }

    public void SetInterfaceState(InterfaceState state)
    {
        switch (state)
        {
            case InterfaceState.Default:
                leftSideButton.SetActive(true);
                rightSideButton.SetActive(true);
                break;
            case InterfaceState.Focused:
                leftSideButton.SetActive(false);
                rightSideButton.SetActive(false);
                break;
        }
    }

    private void TogglePauseGame()
    {
        isPaused = !isPaused;
        if (isPaused) PauseGame();
        else ResumeGame();
    }

    public void ResumeGame()
    {
        if(isConfirmingExit) return;
        isPaused = false;
        pauseMenu.SetActive(false);
        Time.timeScale = 1f;
        CloseOptions();
        CloseConfirmQuit();
    }

    private void PauseGame()
    {
        isPaused = true;
        pauseMenu.SetActive(true);
        Time.timeScale = 0f;
    }

    public void OpenOptions()
    {
        if(isConfirmingExit) return;
        pauseMenuContent.SetActive(false);
        pauseOptionsContent.SetActive(true);
    }

    public void CloseOptions()
    {
        pauseOptionsContent.SetActive(false);
        pauseMenuContent.SetActive(true);
    }

    public void OpenConfirmQuit()
    {
        if(isConfirmingExit) return;
        confirmExitPanel.SetActive(true);
        isConfirmingExit = true;
    }

    public void CloseConfirmQuit()
    {
        confirmExitPanel.SetActive(false);
        isConfirmingExit = false;
    }

    public void ConfirmQuit()
    {

        GameManager.Instance.LoadMainMenu();
    }
}

public enum InterfaceState
{
    Default,
    Focused
}
