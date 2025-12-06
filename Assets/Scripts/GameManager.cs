using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance; 

    TMP_Text timerText;
    TMP_Text scoreText;
    TMP_Text livesText;

    public float startTime = 120f; 
    private float currentTime;

    private int score = 0;

    public HealthBar playerHealthBar;

    void Awake()
    {
        // Singleton setup
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject); 
        }
    }
    void Start()
    {
        FindTextComponents();
        currentTime = startTime;
        SceneManager.sceneLoaded += OnSceneLoaded;
        UpdateUI();
    }

    void Update()
    {
        currentTime -= Time.deltaTime;
        currentTime = Mathf.Clamp(currentTime, 0, startTime);

        UpdateUI();
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateUI();
    }

    public void UpdateUI()
    {
        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(currentTime / 60f);
            int seconds = Mathf.FloorToInt(currentTime % 60f);
            timerText.text = $"Timer: {minutes:00}:{seconds:00}";
        }

        if (scoreText != null)
            scoreText.text = $"Score: {score}";

        if (livesText != null && playerHealthBar != null)
            livesText.text = $"Lives: {playerHealthBar.CurrentLives}";
    }

    // To persist across scenes.
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        FindTextComponents();
        UpdateUI();
    }

    void FindTextComponents()
    {
        timerText = GameObject.Find("Timer")?.GetComponent<TMP_Text>();
        scoreText = GameObject.Find("Score")?.GetComponent<TMP_Text>();
        livesText = GameObject.Find("Lives")?.GetComponent<TMP_Text>();
    }

    void OnLevelLoad(Scene scene, LoadSceneMode mode)
    {
        currentTime = startTime;
    }
}
