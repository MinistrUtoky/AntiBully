using System;
using System.Collections;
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

    public static event Action<GameState> OnGameStateChanged;
    public static event Action OnGameRestart;

    [Header("References")]
    [SerializeField] private Board board;
    [SerializeField] private ShapeSpawner shapeGenerator;
    [SerializeField] private ShapePanel shapePanel;
    [SerializeField] private LevelScriptable config;
    [SerializeField] private ScoreManager scoreManager;

    private bool isProcessingPlacement = false;

    public GameState CurrentState { get; private set; } = GameState.MainMenu;
    public GameMode CurrentMode { get; private set; } = GameMode.Classic;
    public Board Board => board;
    public LevelScriptable Config => config;
    public ScoreManager ScoreManager => scoreManager;

    private void Start() => ChangeState(GameState.MainMenu);    
    private void OnEnable() => InputController.OnShapePlaced += PlaceShape;
    private void OnDisable() => InputController.OnShapePlaced -= PlaceShape;
    
    public void StartGame(GameMode mode)
    {
        CurrentMode = mode;
        scoreManager.ResetScore();
        shapeGenerator.Reset();
        board.Initialize(); 
        GenerateNewShapes();
        ChangeState(GameState.Playing);
    }

    public void RestartGame()
    {
        OnGameRestart?.Invoke();
        StartGame(CurrentMode);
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
        scoreManager.AddPlacementScore(shape.BlockCount);
        StartCoroutine(ProcessAfterPlacement(shape));
    }

    private IEnumerator ProcessAfterPlacement(Shape shape)
    {
        yield return null;
        //yield return new WaitForSecondsRealtime(0.1f);
        if (CurrentState != GameState.Playing)
        {
            isProcessingPlacement = false;
            yield break;
        }
        int clearedLines = board.CheckAndClearLines();
        if (clearedLines > 0)
        {
            scoreManager.AddLineClearScore(clearedLines);
            //yield return new WaitForSecondsRealtime(0.3f);
            if (CurrentState != GameState.Playing)
            {
                isProcessingPlacement = false;
                yield break;
            }
        }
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
        Shape[] availableShapes = shapePanel.GetAvailableShapes();
        bool canPlaceAny = false;
        foreach (var shape in availableShapes)
        {
            if (shape == null) continue;
            if (board.CanPlaceAnywhere(shape))
            {
                canPlaceAny = true;
                break;
            }
        }
        if (!canPlaceAny) 
            ChangeState(GameState.GameOver);
    }

    public void ChangeState(GameState newState)
    {
        CurrentState = newState;
        OnGameStateChanged?.Invoke(newState);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        ChangeState(GameState.MainMenu);
    }
}
