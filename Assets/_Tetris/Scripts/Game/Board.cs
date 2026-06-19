using System.Collections.Generic;
using UnityEngine;

public class Board : MonoBehaviour
{
    [SerializeField] private BoardCell cellPrefab;
    [SerializeField] private LevelScriptable config;
    [SerializeField] private RectTransform boardRect;
    [SerializeField] private Canvas canvas;

    private BoardCell[,] cells;
    private float cellSizePx;
    private Camera uiCamera;

    public float CellSizePx => cellSizePx;
    public RectTransform RectTransform => boardRect.GetComponent<RectTransform>();
    public Camera UICamera => uiCamera;

    private void Awake()
    {
        uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
    }

    public void Initialize()
    {
        foreach (Transform child in boardRect) Destroy(child.gameObject);
        float maxDim = boardRect.rect.width;
        cellSizePx = maxDim / config.boardWidth;
        cells = new BoardCell[config.boardWidth, config.boardHeight];
        for (int x = 0; x < config.boardWidth; x++)
            for (int y = 0; y < config.boardHeight; y++)
            {
                BoardCell cell = Instantiate(cellPrefab, boardRect);
                RectTransform rt = cell.RectTransform;
                rt.anchorMin = new Vector2(0, 0);
                rt.anchorMax = new Vector2(0, 0);
                rt.pivot = new Vector2(0, 0);
                rt.sizeDelta = new Vector2(CellSizePx * 0.92f, CellSizePx * 0.92f);
                rt.anchoredPosition = new Vector2(x * CellSizePx, y * CellSizePx);
                cell.Initialize(new Vector2Int(x, y), config.emptyCellColor, config.filledCellColor);
                cells[x, y] = cell;
            }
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
        foreach (var offset in shape.CurrentBlocks)
            cells[gridPos.x + offset.x, gridPos.y + offset.y].Fill(shape.Color);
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

    public BoardCell GetCell(int x, int y)
    {
        if (x >= 0 && x < config.boardWidth && y >= 0 && y < config.boardHeight)
            return cells[x, y];
        return null;
    }
}
