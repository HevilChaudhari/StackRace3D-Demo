using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public const int TotalLevels = 10;
    private const string MainMenuSceneName = "MainMenu";
    private const string UnlockedLevelKey = "UnlockedLevel";
    private const string LevelCompletedKeyPrefix = "LevelCompleted_";
    private const string LevelBestScoreKeyPrefix = "LevelBestScore_";

    private static GameManager _instance;

    public static GameManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<GameManager>();

                if (_instance == null)
                {
                    GameObject singletonObject = new GameObject(typeof(GameManager).Name);
                    _instance = singletonObject.AddComponent<GameManager>();
                }
            }

            return _instance;
        }
    }

    public static event Action<GameState> OnGameStateChanged;
    public static event Action<AddScore> OnScoreStateChanged;

    public GameState state;
    public AddScore score;

    public int numberOfBlocksAttech = 1;
    public int multiplier = 0;
    public int totalScore;
    public int currentLevelIndex = 1;
    public bool openLevelSelectOnMenuLoad = false;

    private bool isGameStarted = false;

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        Application.targetFrameRate = 90;
        SyncLevelFromScene(SceneManager.GetActiveScene().name);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ResetLevelStats();
        SyncLevelFromScene(scene.name);
    }

    private void SyncLevelFromScene(string sceneName)
    {
        if (sceneName.StartsWith("LVL") && int.TryParse(sceneName.Substring(3), out int parsedLevel))
        {
            currentLevelIndex = Mathf.Clamp(parsedLevel, 1, TotalLevels);
        }
    }

    private void ResetLevelStats()
    {
        numberOfBlocksAttech = 1;
        multiplier = 0;
        totalScore = 0;
        isGameStarted = false;
    }

    private void Update()
    {
        if (state == GameState.ready && !isGameStarted && Input.GetMouseButtonDown(0))
        {
            if (!GridMovement.IsPointerOverItemUI())
            {
                isGameStarted = true;
                UpdateGameState(GameState.playing);
            }
        }
    }

    public void UpdateGameState(GameState newState)
    {
        state = newState;

        switch (newState)
        {
            case GameState.mainmenu:
            case GameState.levelSelect:
            case GameState.ready:
                ResetLevelStats();
                break;
            case GameState.playing:
                isGameStarted = true;
                break;
            case GameState.restart:
                break;
            case GameState.bonus:
                break;
            case GameState.finish:
                SaveLevelProgress();
                break;
        }

        OnGameStateChanged?.Invoke(newState);
    }

    public void UpdateScoreState(AddScore newAddScore)
    {
        score = newAddScore;

        switch (newAddScore)
        {
            case AddScore.addScore:
                totalScore++;
                break;
            case AddScore.multiplierScore:
                totalScore *= Mathf.Max(1, multiplier);
                break;
        }

        OnScoreStateChanged?.Invoke(newAddScore);
    }

    private void SaveLevelProgress()
    {
        PlayerPrefs.SetInt(LevelCompletedKeyPrefix + currentLevelIndex, 1);

        int bestScore = GetLevelBestScore(currentLevelIndex);
        if (totalScore > bestScore)
        {
            PlayerPrefs.SetInt(LevelBestScoreKeyPrefix + currentLevelIndex, totalScore);
        }

        int unlocked = GetHighestUnlockedLevel();
        if (currentLevelIndex >= unlocked && currentLevelIndex < TotalLevels)
        {
            PlayerPrefs.SetInt(UnlockedLevelKey, currentLevelIndex + 1);
        }

        PlayerPrefs.Save();
    }

    public int GetHighestUnlockedLevel()
    {
        return Mathf.Clamp(PlayerPrefs.GetInt(UnlockedLevelKey, 1), 1, TotalLevels);
    }

    public bool IsLevelCompleted(int levelNumber)
    {
        return PlayerPrefs.GetInt(LevelCompletedKeyPrefix + levelNumber, 0) == 1;
    }

    public int GetLevelBestScore(int levelNumber)
    {
        return PlayerPrefs.GetInt(LevelBestScoreKeyPrefix + levelNumber, 0);
    }

    public void LoadMainMenu(bool openLevelSelect = false)
    {
        openLevelSelectOnMenuLoad = openLevelSelect;
        ResetLevelStats();
        SceneManager.LoadScene(MainMenuSceneName);
    }

    public void LoadLevel(int levelNumber)
    {
        currentLevelIndex = Mathf.Clamp(levelNumber, 1, TotalLevels);
        ResetLevelStats();
        SceneManager.LoadScene($"LVL{currentLevelIndex:D2}");
    }

    public void RestartCurrentLevel()
    {
        ResetLevelStats();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoadNextLevel()
    {
        if (currentLevelIndex < TotalLevels)
        {
            LoadLevel(currentLevelIndex + 1);
        }
        else
        {
            LoadMainMenu(true);
        }
    }

    private void OnDestroy()
    {
        if (_instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            _instance = null;
        }
    }
}

public enum GameState
{
    mainmenu,
    levelSelect,
    ready,
    playing,
    restart,
    bonus,
    finish,
}

public enum AddScore
{
    addScore,
    multiplierScore
}
