using TMPro;
using UnityEngine;

public class GameUI : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text livesText;
    [SerializeField] private TMP_Text timerText;

    private void Update()
    {
        scoreText.text = GameManager.Instance.ScoreText;
        livesText.text = GameManager.Instance.LivesText;
        timerText.text = GameManager.Instance.TimerText;
    }


}
