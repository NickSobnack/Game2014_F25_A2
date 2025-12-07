using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public string ScoreText { get; private set; }
    public string LivesText { get; private set; }
    public string TimerText { get; private set; }

    public float startTime = 120f; 
    private float currentTime;
    
    [SerializeField] private int maxLives = 3;
    private int currentLives;

    private int score = 0;
    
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
        
        currentLives = maxLives;
    }
    void Start()
    {
        currentTime = startTime;
        SceneManager.sceneLoaded += OnSceneLoaded;
        UpdateUI(); 
        
        StartLevel();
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
        int minutes = Mathf.FloorToInt(currentTime / 60f);
        int seconds = Mathf.FloorToInt(currentTime % 60f);
        TimerText = $"Timer: {minutes:00}:{seconds:00}";
        ScoreText = $"Score: {score}";
        LivesText = $"Lives: {currentLives}";
    }

    public void DecrementLives()
    {
        currentLives--;
    }

    public int GetCurrentLives()
    {
        return currentLives;
    }

    public void GameOver()
    {
        SceneManager.LoadScene("GameOver");
    }
    
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StartLevel();
    }
    
    private void StartLevel()
    {
        currentTime = startTime;
        UpdateUI();
        
        CollectibleSpawner[] spawners = FindObjectsOfType<CollectibleSpawner>();
        foreach (var spawner in spawners)
        {
            spawner.SpawnCluster();
        }
    }
}
