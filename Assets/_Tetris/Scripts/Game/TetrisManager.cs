using System;
using UnityEngine;

public class TetrisManager : Singleton<TetrisManager>
{
    public enum GameState
    {
        MainMenu,
        Playing,
        Paused,
        GameOver
    }

    public enum GameMode
    {
        Classic,
        Marathon,
        Daily
    }

    public enum MarathonDifficulty
    {
        Easy, //50 lines to clear
        Medium, // 100 ^
        Hard // 200
    }

    public static event Action<GameState> OnGameStateChanged;
    public static event Action OnGameover;
    public static event Action OnMainmenu;


    [Header("References")]
    [SerializeField] private Board board;
    [SerializeField] private ShapeSpawner shapeGenerator;
    [SerializeField] private ShapePanel shapePanel;
    [SerializeField] private LevelScriptable config;
    [SerializeField] private ScoreManager scoreManager;

    private bool isProcessingPlacement = false;
    private int _linesLeft = 50;

    public GameState CurrentState { get; private set; } = GameState.MainMenu;
    public GameMode CurrentMode { get; private set; } = GameMode.Classic;
    public MarathonDifficulty CurrentMarathonDifficulty { get; private set; } = MarathonDifficulty.Easy;
    public Board Board => board;
    public LevelScriptable Config => config;
    public ScoreManager ScoreManager => scoreManager;
    public int LinesLeft => _linesLeft;

    private void Start()
    {
        InputController.OnShapePlaced += PlaceShape;
        ChangeState(GameState.MainMenu);
    }
    private void OnDestroy() => InputController.OnShapePlaced -= PlaceShape;

    public void StartGame(GameMode mode, MarathonDifficulty difficulty)
    {
        CurrentMode = mode;
        CurrentMarathonDifficulty = difficulty;
        isProcessingPlacement = false;
        _linesLeft = CurrentMarathonDifficulty == MarathonDifficulty.Easy ? 
                        config.marathonEasy : 
                        (CurrentMarathonDifficulty == MarathonDifficulty.Medium ? 
                            config.marathonMedium : config.marathonHard);
        scoreManager.ResetScore();
        shapeGenerator.Reset();
        board.Initialize(); 
        GenerateNewShapes();
        ChangeState(GameState.Playing);
    }

    public void RestartGame()
    {
        StartGame(CurrentMode, CurrentMarathonDifficulty);
    }

    public void PauseGame()
    {
        if (CurrentState == GameState.Playing)
        {
            ChangeState(GameState.Paused);
            Time.timeScale = 0f;
        }
    }

    public void ResumeGame()
    {
        if (CurrentState == GameState.Paused)
        {
            Time.timeScale = 1f;
            ChangeState(GameState.Playing);
        }
    }
    
    public void PlaceShape(Shape shape, Vector2Int position)
    {
        if (CurrentState != GameState.Playing || isProcessingPlacement) return; 
        isProcessingPlacement = true;
        board.PlaceShape(shape, position);
        int clearedLines = board.CheckAndClearLines();
        if (clearedLines > 0)
        {
            if (CurrentMode == GameMode.Marathon)
            {
                _linesLeft = Mathf.Max(0, _linesLeft - clearedLines);
            }
            scoreManager.AddLineClearScore(clearedLines, shape.BlockCount);
        }
        else 
            scoreManager.AddNoLinePlacedScore(shape.BlockCount);
        shapePanel.RemoveShape(shape);
        if (!shapePanel.HasAvailableShapes())
            GenerateNewShapes();
        CheckGameOver();
        isProcessingPlacement = false;
    }

    private void GenerateNewShapes() =>
        shapePanel.SetShapes(shapeGenerator.GenerateShapes(config.shapesPerSet));   

    private void CheckGameOver()
    {
        if (CurrentMode == GameMode.Marathon)
        {
            if (_linesLeft < 1)
                ChangeState(GameState.GameOver);
        }
        Shape[] availableShapes = shapePanel.GetAvailableShapes();
        bool canPlaceAny = false;
        foreach (Shape shape in availableShapes)
        {
            if (shape == null) continue;
            if (board.CanPlaceAnywhere(shape))
            {
                canPlaceAny = true;
                break;
            }
        }
        if (!canPlaceAny)
        {
            ChangeState(GameState.GameOver);
        }
    }

    public void ChangeState(GameState newState)
    {
        if (newState == GameState.GameOver)
            OnGameover?.Invoke();
        else if (newState == GameState.MainMenu)
            OnMainmenu?.Invoke();
        CurrentState = newState;
        OnGameStateChanged?.Invoke(newState);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        ChangeState(GameState.MainMenu);
    }
}
