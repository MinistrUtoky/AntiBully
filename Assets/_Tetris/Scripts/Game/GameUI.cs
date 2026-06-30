using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameUI : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private Button pauseButton;
    [SerializeField] private TMP_Text bestScoreText;
    [SerializeField] private string scoreName;
    [SerializeField] private string bestScoreName;
    [SerializeField] private string linesLeftName;

    private void Start()
    {      
        ScoreManager.OnScoreChanged -= UpdateScore;
        ScoreManager.OnScoreChanged += UpdateScore;
        UpdateScore(0); 
        pauseButton.onClick.AddListener(() => TetrisManager.Instance.PauseGame());
    }
    private void OnDestroy() => ScoreManager.OnScoreChanged -= UpdateScore;
    private void UpdateScore(int score)
    {
        scoreText.text = $"{scoreName}: {score}";
        if (TetrisManager.Instance.CurrentMode == TetrisManager.GameMode.Classic)
        {
            if (score < SaveManager.BestScore)
                bestScoreText.text = $"{bestScoreName}: {SaveManager.BestScore}";
            else
                bestScoreText.text = $"{bestScoreName}: {score}";
        }
        else if (TetrisManager.Instance.CurrentMode == TetrisManager.GameMode.Marathon)
        {
            bestScoreText.text = $"{linesLeftName}: {TetrisManager.Instance.LinesLeft}";
        }
    }
}