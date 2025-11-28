using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public sealed class GameManager : MonoBehaviour
{
    private static GameManager _instance;
    public static GameManager Instance
    {
        get
        {
            if (_instance == null)
            {
                Debug.LogError("GameManager instance is null!");
            }
            return _instance;
        }
    }

    [Header("Game State")]
    public int currentScore = 0;
    public bool isGamePaused = false;

    [Header("UI Game")]
    public GameObject pauseMenuUI;
    public GameObject playerStatusUI;
    public GameObject gameOverUI;
    public Button restartButton;
    public TMP_Text scoreText;
    public Slider HPBar;          // Player HP bar
    public Slider AiFriendHPBar;  // AiFriend HP bar

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        if (restartButton != null)
        {
            restartButton.onClick.AddListener(RestartGame);
        }

        if (gameOverUI != null)
        {
            gameOverUI.SetActive(false);
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (gameOverUI != null)
        {
            gameOverUI.SetActive(false); // close GameOverUI after scene load
        }

        if (playerStatusUI != null)
        {
            playerStatusUI.SetActive(false); // ✅ keep status panel hidden until Tab is pressed
        }

        Time.timeScale = 1f;
    }

    public void UpdatePlayerHealthBar(int currentHealth, int maxHealth)
    {
        if (HPBar != null)
        {
            HPBar.maxValue = maxHealth;
            HPBar.value = Mathf.Clamp(currentHealth, 0, maxHealth);
        }
    }

    public void UpdateAiFriendHealthBar(int currentHealth, int maxHealth)
    {
        if (AiFriendHPBar != null)
        {
            AiFriendHPBar.maxValue = maxHealth;
            AiFriendHPBar.value = Mathf.Clamp(currentHealth, 0, maxHealth);
        }
    }

    public void ShowGameOverUI()
    {
        if (playerStatusUI != null)
        {
            playerStatusUI.SetActive(false); // hide status panel on death
        }

        if (gameOverUI != null)
        {
            gameOverUI.SetActive(true); // show GameOverUI
        }

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Debug.Log("RestartGame called");

        if (playerStatusUI != null)
        {
            playerStatusUI.SetActive(false); // hide before reload
        }

        if (gameOverUI != null)
        {
            gameOverUI.SetActive(false); // hide before reload
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadScene(string sceneName)
    {
        Debug.Log($"Loading scene: {sceneName}");
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }

    public void AddScore(int amount)
    {
        currentScore += amount;
        if (scoreText != null)
        {
            scoreText.text = currentScore.ToString();
        }
    }

    public void TogglePause()
    {
        isGamePaused = !isGamePaused;
        Time.timeScale = isGamePaused ? 0f : 1f;

        if (pauseMenuUI != null)
        {
            pauseMenuUI.SetActive(isGamePaused);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }


}
