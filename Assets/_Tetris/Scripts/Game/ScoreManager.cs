using UnityEngine;
using System;

public class ScoreManager : MonoBehaviour
{
    public static event Action<int> OnScoreChanged;

    [SerializeField] private LevelScriptable config;

    public int CurrentScore { get; private set; }

    public void ResetScore()
    {
        CurrentScore = 0;
        OnScoreChanged?.Invoke(CurrentScore);
    }

    public void AddPlacementScore(int blockCount)
    {
        CurrentScore += blockCount * config.pointsPerBlock;
        OnScoreChanged?.Invoke(CurrentScore);
    }

    public void AddLineClearScore(int linesCleared)
    {
        int index = Mathf.Clamp(linesCleared - 1, 0, config.lineClearPoints.Length - 1);
        int points = config.lineClearPoints[index];
        float multiplier = config.lineClearMultipliers[index];

        CurrentScore += Mathf.RoundToInt(points * multiplier);
        OnScoreChanged?.Invoke(CurrentScore);
    }
}
