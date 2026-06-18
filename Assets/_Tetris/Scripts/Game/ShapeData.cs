using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ShapeData
{
    public enum Category
    {
        Single,
        Line,
        Square,
        LShape,
        TShape,
        SZShape,
        Corner,
        Plus,
        Other
    }

    public string shapeName;
    public int width;
    public int height;
    public int blockCount;
    public List<Vector2Int> grid = new();
    public Category category;
    public Color color;
    public bool isLine;

    public List<Vector2Int> GetNormalizedBlocks()
    {
        if (grid.Count == 0) return grid;

        int minX = int.MaxValue, minY = int.MaxValue;
        foreach (var b in grid)
        {
            if (b.x < minX) minX = b.x;
            if (b.y < minY) minY = b.y;
        }

        List<Vector2Int> normalized = new List<Vector2Int>(grid.Count);
        foreach (var b in grid)
            normalized.Add(new Vector2Int(b.x - minX, b.y - minY));

        return normalized;
    }
}