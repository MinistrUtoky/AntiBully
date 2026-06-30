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
    private Vector2 cellShift;
    private Camera uiCamera;
    private bool _isHardmode = false;

    public float CellSizePx => cellSizePx;
    public Vector2 CellShift => cellShift;
    public RectTransform RectTransform => boardRect.GetComponent<RectTransform>();
    public Camera UICamera => uiCamera;

    private void Awake()
    {
        uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
    }

    public void Initialize()
    {
        if (_isHardmode) { config.boardWidth = 10; config.boardHeight = 10; }
        else { config.boardWidth = 8; config.boardHeight = 8; }
        foreach (Transform child in boardRect) Destroy(child.gameObject);
        float minDim = Mathf.Min(boardRect.rect.width, boardRect.rect.height);
        cellSizePx = minDim / config.boardWidth;
        cells = new BoardCell[config.boardWidth, config.boardHeight];
        cellShift = new Vector2((boardRect.rect.width - minDim) / 2f, (boardRect.rect.height - minDim) / 2f);
        for (int x = 0; x < config.boardWidth; x++)
            for (int y = 0; y < config.boardHeight; y++)
            {
                BoardCell cell = Instantiate(cellPrefab, boardRect);
                RectTransform rt = cell.RectTransform;
                rt.anchorMin = new Vector2(0, 0);
                rt.anchorMax = new Vector2(0, 0);
                rt.pivot = new Vector2(0, 0);
                rt.sizeDelta = new Vector2(CellSizePx * 0.92f, CellSizePx * 0.92f);
                rt.anchoredPosition = new Vector2(x * CellSizePx + cellShift.x, y * CellSizePx + cellShift.y);
                cell.Initialize(new Vector2Int(x, y), config.emptyCellColor);
                cells[x, y] = cell;
            }
    }

    public bool CanPlace(Shape shape, Vector2Int gridPos)
    {
        foreach (Vector2Int offset in shape.CurrentBlocks)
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
        int baseRotationStage = shape.RotationStage;
        for (int x = 0; x < config.boardWidth; x++)
            for (int y = 0; y < config.boardHeight; y++)
            {
                for (int i = 0; i < 4; i++)
                {
                    if (CanPlace(shape, new Vector2Int(x, y)))
                    {
                        shape.Rotate(baseRotationStage + 4 - shape.RotationStage);
                        return true;
                    }
                    shape.Rotate();
                }
            }
        return false;
    }

    public void PlaceShape(Shape shape, Vector2Int gridPos)
    {
        foreach (Vector2Int offset in shape.CurrentBlocks)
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

    public void SetHardmode(bool mode) { _isHardmode = mode; }
}
