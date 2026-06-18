using UnityEngine;

[CreateAssetMenu(fileName = "LevelScriptable", menuName = "PuzzleLevels/LevelScriptable")]
public class LevelScriptable : ScriptableObject
{
    [Header("Board Settings")]
    public int boardWidth = 8;
    public int boardHeight = 8;
    public float cellSize = 1f;
    public Color emptyCellColor = new (0.15f, 0.15f, 0.15f);
    public Color filledCellColor = new (0.9f, 0.6f, 0.2f);

    [Header("Scoring")]
    public int pointsPerBlock = 1;
    public int[] lineClearPoints = { 10, 30, 60, 100, 150 };
    public float[] lineClearMultipliers = { 1f, 2f, 3f, 4f, 5f };

    [Header("Shape Generation")]
    public int shapesPerSet = 3;
    [Range(0f, 1f)] public float simpleShapeChance = 0.4f;
    [Range(0f, 1f)] public float mediumShapeChance = 0.4f;
    [Range(0f, 1f)] public float complexShapeChance = 0.2f;
    public int guaranteedLineEveryNSets = 3;

    [Header("Game Modes")]
    public int marathonLineTargets = 50;
    public int marathonShapeLimit = 100;
}