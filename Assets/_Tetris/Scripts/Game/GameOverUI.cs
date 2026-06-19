using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private string _scoreWord;

    private void Start()
    {
        ScoreManager.OnScoreChanged -= ResultScore;
        ScoreManager.OnScoreChanged += ResultScore;
        restartButton.onClick.AddListener(() => TetrisManager.Instance.RestartGame());
        mainMenuButton.onClick.AddListener(() => TetrisManager.Instance.GoToMainMenu());
    }

    private void ResultScore(int score) => finalScoreText.text = $"{_scoreWord}: {score}";    
}