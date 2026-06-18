using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class Board : MonoBehaviour
{
    [SerializeField] private BoardCell cellPrefab;
    [SerializeField] private LevelScriptable config;
    [SerializeField] private RectTransform boardRect;

    public int Width => config.boardWidth;
    public int Height => config.boardHeight;

    private BoardCell[,] cells;
    private float cellSizePx;

    public RectTransform RectTransform => GetComponent<RectTransform>();

    public void Initialize()
    {
        foreach (Transform child in boardRect) Destroy(child.gameObject);

        float minDim = Mathf.Min(boardRect.rect.width, boardRect.rect.height);
        cellSizePx = minDim / Mathf.Max(config.boardWidth, config.boardHeight);
        cells = new BoardCell[config.boardWidth, config.boardHeight];
        for (int x = 0; x < config.boardWidth; x++)
        {
            for (int y = 0; y < config.boardHeight; y++)
            {
                BoardCell cell = Instantiate(cellPrefab, boardRect);
                RectTransform rt = cell.RectTransform;
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.sizeDelta = new Vector2(cellSizePx * 0.92f, cellSizePx * 0.92f);

                float offsetX = (x - (config.boardWidth - 1) / 2f) * cellSizePx;
                float offsetY = (y - (config.boardHeight - 1) / 2f) * cellSizePx;
                rt.anchoredPosition = new Vector2(offsetX, offsetY);

                cell.Initialize(new Vector2Int(x, y), config.emptyCellColor, config.filledCellColor);
                cells[x, y] = cell;
            }
        }
    }

    public Vector2Int LocalPointToGrid(Vector2 localPoint)
    {
        int x = Mathf.RoundToInt(localPoint.x / cellSizePx + (config.boardWidth - 1) / 2f);
        int y = Mathf.RoundToInt(localPoint.y / cellSizePx + (config.boardHeight - 1) / 2f);
        return new Vector2Int(x, y);
    }

    public Vector2 GridToLocalPosition(Vector2Int gridPos)
    {
        float offsetX = (gridPos.x - (config.boardWidth - 1) / 2f) * cellSizePx;
        float offsetY = (gridPos.y - (config.boardHeight - 1) / 2f) * cellSizePx;
        return new Vector2(offsetX, offsetY);
    }


    public bool CanPlace(Shape shape, Vector2Int gridPos)
    {
        foreach (var offset in shape.CurrentBlocks)
        {
            int x = gridPos.x + offset.x;
            int y = gridPos.y + offset.y;
            if (x < 0 || x >= config.boardWidth || y < 0 || y >= config.boardHeight)
                return false;
            if (cells[x, y].IsOccupied)
                return false;
        }
        return true;
    }

    public bool CanPlaceAnywhere(Shape shape)
    {
        for (int x = 0; x < config.boardWidth; x++)
            for (int y = 0; y < config.boardHeight; y++)
                if (CanPlace(shape, new Vector2Int(x, y)))
                    return true;
        return false;
    }

    public void PlaceShape(Shape shape, Vector2Int gridPos)
    {
        Color col = shape.Color;
        foreach (var offset in shape.CurrentBlocks)
            cells[gridPos.x + offset.x, gridPos.y + offset.y].Fill(col);
    }

    public int CheckAndClearLines()
    {
        List<int> rows = new (), cols = new ();
        for (int y = 0; y < config.boardHeight; y++)
        {
            bool full = true;
            for (int x = 0; x < config.boardWidth; x++)
                if (!cells[x, y].IsOccupied) { full = false; break; }
            if (full) rows.Add(y);
        }
        for (int x = 0; x < config.boardWidth; x++)
        {
            bool full = true;
            for (int y = 0; y < config.boardHeight; y++)
                if (!cells[x, y].IsOccupied) { full = false; break; }
            if (full) cols.Add(x);
        }
        foreach (int r in rows)
            for (int x = 0; x < config.boardWidth; x++)
                cells[x, r].Clear();
        foreach (int c in cols)
            for (int y = 0; y < config.boardHeight; y++)
                cells[c, y].Clear();
        return rows.Count + cols.Count;
    }

    public void ClearBoard()
    {
        for (int x = 0; x < config.boardWidth; x++)
            for (int y = 0; y < config.boardHeight; y++)
                cells[x, y].Clear();
    }

    public BoardCell GetCell(int x, int y)
    {
        if (x >= 0 && x < config.boardWidth && y >= 0 && y < config.boardHeight)
            return cells[x, y];
        return null;
    }
}
