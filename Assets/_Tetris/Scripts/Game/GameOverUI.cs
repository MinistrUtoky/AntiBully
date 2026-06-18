using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button mainMenuButton;

    private void OnEnable() => ShowResults(); 
    private void Start()
    {
        restartButton.onClick.AddListener(() => TetrisManager.Instance.RestartGame());
        mainMenuButton.onClick.AddListener(() => TetrisManager.Instance.GoToMainMenu());
    }

    private void ShowResults()
    {
        int score = TetrisManager.Instance.ScoreManager.CurrentScore;
        finalScoreText.text = $"Score: {score}";
    }
}