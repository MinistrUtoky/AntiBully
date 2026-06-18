using UnityEngine;
using UnityEngine.UI;

public class PauseUI : MonoBehaviour
{
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button mainMenuButton;

    private void Start()
    {
        resumeButton.onClick.AddListener(() => TetrisManager.Instance.ResumeGame());
        restartButton.onClick.AddListener(() =>
        {
            Time.timeScale = 1f;
            TetrisManager.Instance.RestartGame();
        });
        mainMenuButton.onClick.AddListener(() => TetrisManager.Instance.GoToMainMenu());
    }
}