using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private Button pauseButton;
    
    private void Start()
    {      
        ScoreManager.OnScoreChanged -= UpdateScore;
        ScoreManager.OnScoreChanged += UpdateScore;
        UpdateScore(0); 
        pauseButton.onClick.AddListener(() => TetrisManager.Instance.PauseGame());
    }
    private void UpdateScore(int score) => scoreText.text = $"{score}";    
}