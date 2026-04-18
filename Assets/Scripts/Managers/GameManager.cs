using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Game Data")]
    public GameData gameData;

    [Header("Scenes")]
    public string gameStartScene = "GameStart";
    public string levelOneScene = "LevelOne";
    public string quizScene = "QuizScene";
    public string levelTwoScene = "LevelTwo";
    public string coinFlipScene = "CoinFlipScene";
    public string finalBossScene = "FinalBoss";
    public string gameOverScene = "GameOver";
    public string winScene = "WinScene";

    private static GameManager instance;
    public static GameManager Instance => instance;

    private int itemsCollected = 0;
    private bool levelComplete = false;
    private string lastLevelScene = "LevelOne";
    private float savedTimeBeforeLevel = 60f;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        if (gameData == null)
        {
            Debug.LogError("No GameData in GameManager");
        }

        LoadLastLevelFromPlayerPrefs();
    }

    void Start()
    {
        if (gameData != null && !PlayerPrefs.HasKey("GameData_CurrentTime"))
        {
            gameData.ResetData();
            savedTimeBeforeLevel = gameData.CurrentTime;
        }
        else if (gameData != null && PlayerPrefs.HasKey("GameData_CurrentTime"))
        {
            LoadGameDataFromPlayerPrefs();
            savedTimeBeforeLevel = gameData.CurrentTime;
        }
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        string sceneName = scene.name;
        Debug.Log($"Scene loaded: {sceneName}");

        if (sceneName == gameOverScene)
        {
            Debug.Log("GameOver scene loaded, NOT updating lastLevelScene");
            return;
        }

        if (sceneName == levelOneScene || sceneName == levelTwoScene || sceneName == finalBossScene)
        {
            // —¡–¿—€¬¿≈Ã  ŒÀÀ»◊≈—“¬Œ œ–≈ƒÃ≈“Œ¬ œ–» «¿√–”« ≈ ”–Œ¬Õﬂ
            itemsCollected = 0;
            levelComplete = false;

            lastLevelScene = sceneName;
            SaveLastLevelToPlayerPrefs();
            Debug.Log($"Last level scene updated to: {lastLevelScene}");

            savedTimeBeforeLevel = gameData.CurrentTime;
            Debug.Log($"Saved time before level: {savedTimeBeforeLevel}");
        }
    }

    void Update()
    {
        if (IsGameLevel() && !levelComplete)
        {
            if (gameData != null)
            {
                gameData.CurrentTime -= Time.deltaTime;
                SaveGameDataToPlayerPrefs();

                if (gameData.CurrentTime <= 0)
                {
                    gameData.CurrentTime = 0;
                    GameOver();
                }
            }
        }
    }

    private bool IsGameLevel()
    {
        string scene = SceneManager.GetActiveScene().name;
        return scene == levelOneScene || scene == levelTwoScene || scene == finalBossScene;
    }

    private void SaveLastLevelToPlayerPrefs()
    {
        PlayerPrefs.SetString("LastLevelScene", lastLevelScene);
        PlayerPrefs.Save();
    }

    private void LoadLastLevelFromPlayerPrefs()
    {
        if (PlayerPrefs.HasKey("LastLevelScene"))
        {
            lastLevelScene = PlayerPrefs.GetString("LastLevelScene");
        }
        else
        {
            lastLevelScene = levelOneScene;
        }
    }

    private void SaveGameDataToPlayerPrefs()
    {
        if (gameData != null)
        {
            PlayerPrefs.SetFloat("GameData_CurrentTime", gameData.CurrentTime);
            PlayerPrefs.Save();
        }
    }

    private void LoadGameDataFromPlayerPrefs()
    {
        if (gameData != null && PlayerPrefs.HasKey("GameData_CurrentTime"))
        {
            gameData.CurrentTime = PlayerPrefs.GetFloat("GameData_CurrentTime");
        }
    }

    public void StartGame()
    {
        if (gameData != null)
        {
            gameData.ResetData();
            savedTimeBeforeLevel = gameData.CurrentTime;
            SaveGameDataToPlayerPrefs();
        }
        itemsCollected = 0;
        levelComplete = false;
        lastLevelScene = levelOneScene;
        SaveLastLevelToPlayerPrefs();
        SceneManager.LoadScene(levelOneScene);
    }

    public void StartLevel(string levelName)
    {
        itemsCollected = 0;
        levelComplete = false;
        SceneManager.LoadScene(levelName);
    }

    public void CollectItem()
    {
        if (levelComplete) return;

        itemsCollected++;
        Debug.Log($"Items collected: {itemsCollected}/{gameData.itemsToCollect}");

        if (itemsCollected >= gameData.itemsToCollect)
        {
            CompleteLevel();
        }
    }

    private void CompleteLevel()
    {
        if (levelComplete) return;
        levelComplete = true;

        string currentScene = SceneManager.GetActiveScene().name;

        if (currentScene == levelOneScene)
        {
            GoToQuizScene();
        }
        else if (currentScene == levelTwoScene)
        {
            GoToCoinFlipScene();
        }
        else if (currentScene == finalBossScene)
        {
            GoToGameWin();
        }
    }

    public void GoToQuizScene()
    {
        SaveGameDataToPlayerPrefs();
        SceneManager.LoadScene(quizScene);
    }

    public void GoToCoinFlipScene()
    {
        SaveGameDataToPlayerPrefs();
        SceneManager.LoadScene(coinFlipScene);
    }

    public void GoToGameWin()
    {
        SceneManager.LoadScene(winScene);
    }

    public void OnQuizComplete()
    {
        StartLevel(levelTwoScene);
    }

    public void OnQuizWrongAnswer()
    {
        if (gameData != null)
        {
            gameData.ReduceTime();
            SaveGameDataToPlayerPrefs();
            savedTimeBeforeLevel = gameData.CurrentTime;
        }
        GoToQuizScene();
    }

    public void OnCoinFlipComplete()
    {
        StartLevel(finalBossScene);
    }

    public void OnCoinFlipLose()
    {
        if (gameData != null)
        {
            gameData.ReduceTime();
            SaveGameDataToPlayerPrefs();
            savedTimeBeforeLevel = gameData.CurrentTime;
        }
        GoToCoinFlipScene();
    }

    public void GameOver()
    {
        itemsCollected = 0;
        levelComplete = false;
        Debug.Log($"Game Over! Last level was: {lastLevelScene}");
        Debug.Log($"Restoring time to saved value: {savedTimeBeforeLevel}");

        if (gameData != null)
        {
            gameData.CurrentTime = savedTimeBeforeLevel;
            SaveGameDataToPlayerPrefs();
        }

        SceneManager.LoadScene(gameOverScene);
    }

    public void RestartFromLastLevel()
    {
        Debug.Log($"=== RestartFromLastLevel CALLED ===");
        Debug.Log($"lastLevelScene: {lastLevelScene}");
        Debug.Log($"Restoring time to: {savedTimeBeforeLevel}");

        itemsCollected = 0;
        levelComplete = false;

        if (gameData != null)
        {
            gameData.CurrentTime = savedTimeBeforeLevel;
            SaveGameDataToPlayerPrefs();
        }

        string levelToLoad = lastLevelScene;
        Debug.Log($"Loading level: {levelToLoad}");
        SceneManager.LoadScene(levelToLoad);
    }

    public void RestartFromLevelOne()
    {
        if (gameData != null)
        {
            gameData.ResetData();
            savedTimeBeforeLevel = gameData.CurrentTime;
            SaveGameDataToPlayerPrefs();
        }
        itemsCollected = 0;
        levelComplete = false;
        lastLevelScene = levelOneScene;
        SaveLastLevelToPlayerPrefs();
        StartLevel(levelOneScene);
    }

    public float GetCurrentTime()
    {
        return gameData != null ? gameData.CurrentTime : 0f;
    }

    public int GetItemsCollected()
    {
        return itemsCollected;
    }

    public float GetTimePercent()
    {
        if (gameData != null && gameData.initialTime > 0)
        {
            return gameData.CurrentTime / gameData.initialTime;
        }
        return 0;
    }

    public string GetLastLevelScene()
    {
        return lastLevelScene;
    }
}