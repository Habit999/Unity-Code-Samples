using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    private Animator menuAnimator;

    [SerializeField] private GameObject skipButtonPrompt;
    [SerializeField] private Slider skipProgressionSlider;
    [SerializeField] private float skipDuration = 3f;
    private float skipProgression;

    private bool isStartingCutscene = false;
    private bool isSkippingCutscene = false;

    private void Awake()
    {
        menuAnimator = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        skipButtonPrompt.SetActive(false);

        InputManager.OnSpaceDown += StartCutsceneSkip;
        InputManager.OnSpaceUp += EndCutsceneSkip;
    }

    private void OnDisable()
    {
        InputManager.OnSpaceDown -= StartCutsceneSkip;
        InputManager.OnSpaceUp -= EndCutsceneSkip;
    }

    private void Update()
    {
        if(isSkippingCutscene)
        {
            skipProgression += Time.deltaTime;
            skipProgressionSlider.value = skipProgression / skipDuration;
            if (skipProgressionSlider.value >= 1f)
            {
                isStartingCutscene = false;
                isSkippingCutscene = false;
                StartGame();
            }
        }
    }

    public void StartGame()
    {
        isStartingCutscene = false;
        EndCutsceneSkip();
        GameManager.Instance.LoadGameplay();
    }

    public void OnQuitClicked()
    {
        if (isStartingCutscene) return;
        GameManager.Instance.QuitGame();
    }

    #region Cutscene Management
    public void StartCutscene()
    {
        if(isStartingCutscene) return;
        isStartingCutscene = true;
        menuAnimator.SetTrigger("StartCutscene");
    }

    private void StartCutsceneSkip()
    {
        if(!isStartingCutscene) return;
        skipButtonPrompt.SetActive(true);
        isSkippingCutscene = true;
        skipProgression = 0f;
        skipProgressionSlider.value = 0f;
    }

    private void EndCutsceneSkip()
    {
        if(!isStartingCutscene) return;
        skipButtonPrompt.SetActive(false);
        isSkippingCutscene = false;
    }
    #endregion
}
