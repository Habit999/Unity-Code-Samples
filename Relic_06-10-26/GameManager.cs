using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private int mainMenuSceneIndex = 0;
    [SerializeField] private int gameplaySceneIndex = 1;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else Destroy(gameObject);

        DontDestroyOnLoad(gameObject);
    }

    public void LoadMainMenu()
    {
        SceneManager.LoadScene(mainMenuSceneIndex);
    }

    public void LoadGameplay()
    {
        SceneManager.LoadScene(gameplaySceneIndex);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}