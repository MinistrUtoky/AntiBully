using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private Button pauseButton;

    private void OnEnable()
    {
        ScoreManager.OnScoreChanged += UpdateScore;
        UpdateScore(0);
    }
    private void OnDisable() => ScoreManager.OnScoreChanged -= UpdateScore;
    private void Start() => pauseButton.onClick.AddListener(() => TetrisManager.Instance.PauseGame());
    private void UpdateScore(int score) => scoreText.text = score.ToString();    
}