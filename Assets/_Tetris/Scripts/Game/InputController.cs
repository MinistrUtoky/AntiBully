using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class InputController : MonoBehaviour
{
    public static event Action<Shape, Vector2Int> OnShapePlaced;

    [SerializeField] private Board board;
    [SerializeField] private RectTransform dragLayer;
    [SerializeField] private Canvas canvas;

    private Shape draggingShape;
    private RectTransform dragRT;
    private Transform originalParent;
    private Vector2 originalAnchoredPos;
    private Vector2 dragOffset;
    private Vector2Int lastGridPos = new Vector2Int(-1, -1);
    private bool isValid;

    private Color validHL = new Color(0.2f, 1f, 0.2f, 0.4f);
    private Color invalidHL = new Color(1f, 0.2f, 0.2f, 0.4f);
    
    private Camera uiCamera;
    public int CellWidth => board.Width;
    public int CellHeight => board.Height;
    private void Awake()
    {
        uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay
            ? null
            : canvas.worldCamera;
    }

    private Vector2Int GetPlacementGridPos(Vector2 boardLocal, Shape shape)
    {
        Vector2Int rawGrid = board.LocalPointToGrid(boardLocal);
        List<Vector2Int> blocks = shape.CurrentBlocks;
        int maxX = 0, maxY = 0;
        foreach (var b in blocks)
        {
            if (b.x > maxX) maxX = b.x;
            if (b.y > maxY) maxY = b.y;
        }
        int adjustedX = Mathf.FloorToInt(rawGrid.x - maxX / 2f);
        int adjustedY = Mathf.FloorToInt(rawGrid.y - maxY / 2f);
        return new Vector2Int(adjustedX, adjustedY);
    }

    public void OnBeginDrag(Shape shape, PointerEventData eventData)
    {
        if (TetrisManager.Instance.CurrentState != TetrisManager.GameState.Playing) return;
        draggingShape = shape;
        dragRT = shape.RectTransform;
        originalParent = shape.transform.parent;
        originalAnchoredPos = dragRT.anchoredPosition;
        shape.transform.SetParent(dragLayer, true);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            dragLayer, eventData.position, uiCamera, out Vector2 localPoint);
        dragOffset = dragRT.anchoredPosition - localPoint;
        draggingShape.SetAlpha(0.8f);
    }


    public void OnDrag(PointerEventData eventData)
    {
        if (TetrisManager.Instance.CurrentState != TetrisManager.GameState.Playing)
        {
            CancelDrag();
            return;
        }
        if (draggingShape == null) return;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            dragLayer, eventData.position, uiCamera, out Vector2 localPoint);
        dragRT.anchoredPosition = localPoint + dragOffset;
        Vector2 boardLocal = ConvertToBoardLocal(dragRT.anchoredPosition);
        Vector2Int gridPos = GetPlacementGridPos(boardLocal, draggingShape);
        if (gridPos != lastGridPos)
        {
            ClearHighlights(); 
            isValid = board.CanPlace(draggingShape, gridPos);
            HighlightCells(gridPos, isValid ? validHL : invalidHL);
            lastGridPos = gridPos;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (TetrisManager.Instance.CurrentState != TetrisManager.GameState.Playing)
        {
            CancelDrag();
            return;
        }
        if (draggingShape == null) return;
        ClearHighlights();
        draggingShape.SetAlpha(1f);
        if (isValid)
        {
            print("Drag end is valid");
            Vector2 boardLocal = ConvertToBoardLocal(dragRT.anchoredPosition);
            print($"Board local {boardLocal}");
            Vector2Int gridPos = GetPlacementGridPos(boardLocal, draggingShape);
            print($"Grid pos {gridPos}");
            OnShapePlaced?.Invoke(draggingShape, gridPos);
            draggingShape = null;
        }
        else
        {
            dragRT.SetParent(originalParent, false);
            dragRT.anchoredPosition = originalAnchoredPos;
            draggingShape = null;
        }
        lastGridPos = new Vector2Int(-1, -1);
    }

    private Vector2 ConvertToBoardLocal(Vector2 dragLayerLocal) =>
        board.RectTransform.InverseTransformPoint(dragLayer.TransformPoint(dragLayerLocal));
    
    private void HighlightCells(Vector2Int gridPos, Color color)
    {
        foreach (var offset in draggingShape.CurrentBlocks)
        {
            var cell = board.GetCell(gridPos.x + offset.x, gridPos.y + offset.y);
            if (cell != null && !cell.IsOccupied)
                cell.SetHighlight(color);
        }
    }

    private void ClearHighlights()
    {
        if (draggingShape == null) return;
        foreach (var offset in draggingShape.CurrentBlocks)
        {
            var cell = board.GetCell(lastGridPos.x + offset.x, lastGridPos.y + offset.y);
            if (cell != null) cell.RemoveHighlight();
        }
    }
    private void CancelDrag()
    {
        if (draggingShape == null) return;
        ClearHighlights();
        draggingShape.SetAlpha(1f);
        dragRT.SetParent(originalParent, false);
        dragRT.anchoredPosition = originalAnchoredPos;
        draggingShape = null;
        lastGridPos = new Vector2Int(-1, -1);
    }
}