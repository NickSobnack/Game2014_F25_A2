using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseUI : MonoBehaviour
{
    [SerializeField] private TMP_Text pauseTitle;
    [SerializeField] private Button retryButton;
    [SerializeField] private Button homeButton;

    private void Awake()
    {
        retryButton.onClick.AddListener(OnRetryClicked);
        homeButton.onClick.AddListener(OnHomeClicked);
    }

    private void OnRetryClicked()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        Time.timeScale = 1f; 
        GameManager.Instance.ResetGameState();
    }

    private void OnHomeClicked()
    {
        SceneManager.LoadScene("MainMenuScene");
        Time.timeScale = 1f; 
        GameManager.Instance.ResetGameState();
    }
}
