using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private Image newRecord;
    [SerializeField] private Image succesfullyCollected;
    [SerializeField] private Image failedToCollect;
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private string _scoreWord;

    private void Start()
    {
        TetrisManager.OnGameover += OnFinish;

        newRecord.gameObject.SetActive(false);
        restartButton.onClick.AddListener(() => TetrisManager.Instance.RestartGame());
        mainMenuButton.onClick.AddListener(() => TetrisManager.Instance.GoToMainMenu());
    }
    private void OnDestroy()
    {
        TetrisManager.OnGameover -= OnFinish;
    }
    
    private void OnFinish() 
    { 
        newRecord?.gameObject.SetActive(false);
        succesfullyCollected?.gameObject.SetActive(false);
        failedToCollect?.gameObject.SetActive(false);

        SaveManager.TrySaveBestScore(TetrisManager.Instance.ScoreManager.CurrentScore);
        finalScoreText.text = $"{_scoreWord}: {TetrisManager.Instance.ScoreManager.CurrentScore}";
        if (TetrisManager.Instance.CurrentMode == TetrisManager.GameMode.Marathon)
        {
            if (TetrisManager.Instance.LinesLeft < 1)
                succesfullyCollected?.gameObject.SetActive(true);
            else
                failedToCollect?.gameObject.SetActive(true);
        }
        else if (TetrisManager.Instance.ScoreManager.CurrentScore >= SaveManager.BestScore)
        {
            newRecord.gameObject.SetActive(true);
        }
    }
}