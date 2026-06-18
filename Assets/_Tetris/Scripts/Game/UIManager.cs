using UnityEngine;
using static TetrisManager;

public class UIManager : Singleton<UIManager>
{
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject gamePanel;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject gameOverPanel;

    private void OnEnable()
    {
        TetrisManager.OnGameStateChanged += OnGameStateChanged;
    }

    private void OnDisable()
    {
        TetrisManager.OnGameStateChanged -= OnGameStateChanged;
    }

    private void OnGameStateChanged(GameState state)
    {
        HideAll();

        switch (state)
        {
            case GameState.MainMenu:
                mainMenuPanel.SetActive(true);
                break;
            case GameState.Playing:
                gamePanel.SetActive(true);
                break;
            case GameState.Paused:
                gamePanel.SetActive(true);
                pausePanel.SetActive(true);
                break;
            case GameState.GameOver:
                gamePanel.SetActive(true);
                gameOverPanel.SetActive(true);
                break;
        }
    }

    private void HideAll()
    {
        mainMenuPanel.SetActive(false);
        gamePanel.SetActive(false);
        pausePanel.SetActive(false);
        gameOverPanel.SetActive(false);
    }
}