using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreText;

    public void RetryLevel()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResetGameState();
            SceneManager.LoadScene(GameManager.Instance.lastLevelIndex);
        }
    }

    public void NextLevel()
    {
        if (GameManager.Instance != null)
        {
            // Add 1 to scene index to load next level, if index level = 4, reload the level as it's the last level.
            int nextIndex = GameManager.Instance.lastLevelIndex + 1;

            if (nextIndex > 4)
                nextIndex = 4;

            SceneManager.LoadScene(nextIndex);
        }
    }

    public void MainMenu()
    {
        GameManager.Instance.ResetGameState();
        SceneManager.LoadScene(0);
    }
}
