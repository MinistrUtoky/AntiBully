using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ShapeStorageScriptable", menuName = "PuzzleLevels/ShapeStorageScriptable")]
public class ShapeStorageScriptable : ScriptableObject
{
    public List<ShapeData> allShapes = new List<ShapeData>();

    private void OnEnable()
    {
        if (allShapes.Count == 0)
            GenerateDefaultShapes();
    }

    private void AddShape(string name, ShapeData.Category cat, Color color,
                          bool isLine, params Vector2Int[] blockCoords)
    {
        var data = new ShapeData
        {
            shapeName = name,
            category = cat,
            color = color,
            isLine = isLine,
            grid = new List<Vector2Int>(blockCoords)
        };

        int maxX = 0, maxY = 0;
        foreach (var b in blockCoords)
        {
            if (b.x > maxX) maxX = b.x;
            if (b.y > maxY) maxY = b.y;
        }
        data.width = maxX + 1;
        data.height = maxY + 1;
        data.blockCount = blockCoords.Length;

        allShapes.Add(data);
    }

    private void GenerateDefaultShapes()
    {
        allShapes.Clear();
        AddShape("Single", ShapeData.Category.Single, Color.white, false,
            new Vector2Int(0, 0));

        var lineCol = new Color(1f, 0.5f, 0.5f);
        AddShape("Line2H", ShapeData.Category.Line, lineCol, true,
            new Vector2Int(0, 0), new Vector2Int(1, 0));
        AddShape("Line3H", ShapeData.Category.Line, lineCol, true,
            new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(2, 0));
        AddShape("Line4H", ShapeData.Category.Line, lineCol, true,
            new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(2, 0), new Vector2Int(3, 0));
        AddShape("Line5H", ShapeData.Category.Line, lineCol, true,
            new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(2, 0), new Vector2Int(3, 0), new Vector2Int(4, 0));

        AddShape("Line2V", ShapeData.Category.Line, lineCol, true,
            new Vector2Int(0, 0), new Vector2Int(0, 1));
        AddShape("Line3V", ShapeData.Category.Line, lineCol, true,
            new Vector2Int(0, 0), new Vector2Int(0, 1), new Vector2Int(0, 2));
        AddShape("Line4V", ShapeData.Category.Line, lineCol, true,
            new Vector2Int(0, 0), new Vector2Int(0, 1), new Vector2Int(0, 2), new Vector2Int(0, 3));
        AddShape("Line5V", ShapeData.Category.Line, lineCol, true,
            new Vector2Int(0, 0), new Vector2Int(0, 1), new Vector2Int(0, 2), new Vector2Int(0, 3), new Vector2Int(0, 4));

        var sqCol = new Color(0.5f, 1f, 0.5f);
        AddShape("Square2x2", ShapeData.Category.Square, sqCol, false,
            new Vector2Int(0, 0), new Vector2Int(1, 0),
            new Vector2Int(0, 1), new Vector2Int(1, 1));
        AddShape("Square3x3", ShapeData.Category.Square, sqCol, false,
            new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(2, 0),
            new Vector2Int(0, 1), new Vector2Int(1, 1), new Vector2Int(2, 1),
            new Vector2Int(0, 2), new Vector2Int(1, 2), new Vector2Int(2, 2));

        var lCol = new Color(0.5f, 0.5f, 1f);
        AddShape("SmallL", ShapeData.Category.LShape, lCol, false,
            new Vector2Int(0, 0), new Vector2Int(0, 1), new Vector2Int(1, 1));
        AddShape("MediumL", ShapeData.Category.LShape, lCol, false,
            new Vector2Int(0, 0), new Vector2Int(0, 1), new Vector2Int(0, 2),
            new Vector2Int(1, 2), new Vector2Int(2, 2));
        AddShape("BigL", ShapeData.Category.LShape, lCol, false,
            new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(2, 0),
            new Vector2Int(0, 1),
            new Vector2Int(0, 2), new Vector2Int(1, 2), new Vector2Int(2, 2));

        var tCol = new Color(1f, 1f, 0.5f);
        AddShape("SmallT", ShapeData.Category.TShape, tCol, false,
            new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(2, 0),
            new Vector2Int(1, 1));
        AddShape("MediumT", ShapeData.Category.TShape, tCol, false,
            new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(2, 0),
            new Vector2Int(1, 1), new Vector2Int(1, 2));

        var szCol = new Color(1f, 0.5f, 1f);
        AddShape("SmallS", ShapeData.Category.SZShape, szCol, false,
            new Vector2Int(1, 0), new Vector2Int(2, 0),
            new Vector2Int(0, 1), new Vector2Int(1, 1));
        AddShape("SmallZ", ShapeData.Category.SZShape, szCol, false,
            new Vector2Int(0, 0), new Vector2Int(1, 0),
            new Vector2Int(1, 1), new Vector2Int(2, 1));

        AddShape("Corner2x2", ShapeData.Category.Corner, new Color(0.8f, 0.8f, 0.8f), false,
            new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(0, 1));

        AddShape("Plus3x3", ShapeData.Category.Plus, new Color(1f, 0.8f, 0.2f), false,
            new Vector2Int(1, 0),
            new Vector2Int(0, 1), new Vector2Int(1, 1), new Vector2Int(2, 1),
            new Vector2Int(1, 2));
    }

    public List<ShapeData> GetLineShapes() => allShapes.FindAll(s => s.isLine);
}
