using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class InputController : MonoBehaviour
{
    public static event Action<Shape, Vector2Int> OnShapePlaced;

    [SerializeField] private Board board;
    [SerializeField] private RectTransform dragLayer;

    private Shape draggingShape;
    private RectTransform draggable;
    private Transform originalParent;
    private Vector2 originalAnchoredPos;
    private Vector2 dragOffset;
    private Vector2Int lastGridPos = new Vector2Int(-1, -1);
    private bool isValid;
    private Color validHL = new Color(0.2f, 1f, 0.2f, 0.4f);
    private Color invalidHL = new Color(1f, 0.2f, 0.2f, 0.4f);

    private Vector2Int GetPlacementGridPos(Vector2 posOnBoard, Shape shape)
    {
        Vector2 rawGridFloat = posOnBoard / board.CellSizePx;
        Vector2 centerOffset = shape.GetCenterOffset();
        int x = Mathf.FloorToInt(rawGridFloat.x - centerOffset.x);
        int y = Mathf.FloorToInt(rawGridFloat.y - centerOffset.y);
        return new Vector2Int(x, y);
    }

    public void OnBeginDrag(Shape shape, PointerEventData eventData)
    {
        if (TetrisManager.Instance.CurrentState != TetrisManager.GameState.Playing) return;
        draggingShape = shape;
        draggable = draggingShape.RectTransform;
        originalParent = draggingShape.transform.parent;
        originalAnchoredPos = draggable.anchoredPosition;
        draggingShape.transform.SetParent(dragLayer, true);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            dragLayer, eventData.position, 
            board.UICamera, 
            out Vector2 localPoint);
        dragOffset = draggable.anchoredPosition - localPoint;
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
        RectTransformUtility.ScreenPointToLocalPointInRectangle(dragLayer, 
                                                                eventData.position, 
                                                                board.UICamera, 
                                                                out Vector2 localPoint);
        draggable.anchoredPosition = localPoint + dragOffset;
        print(eventData.position);
        print(draggable.anchoredPosition);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(board.RectTransform,
                                                                eventData.position,
                                                                board.UICamera,
                                                                out Vector2 posOnBoard);

        Vector2Int gridPos = GetPlacementGridPos(posOnBoard + dragOffset, draggingShape);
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
            RectTransformUtility.ScreenPointToLocalPointInRectangle(board.RectTransform,
                                                                    eventData.position,
                                                                    board.UICamera,
                                                                    out Vector2 posOnBoard);
            Vector2Int gridPos = GetPlacementGridPos(posOnBoard + dragOffset, draggingShape);
            OnShapePlaced?.Invoke(draggingShape, gridPos);
            draggingShape = null;
        }
        else
        {
            draggable.SetParent(originalParent, false);
            draggable.anchoredPosition = originalAnchoredPos;
            draggingShape = null;
        }
        lastGridPos = new Vector2Int(-1, -1);
    }
        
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
        draggable.SetParent(originalParent, false);
        draggable.anchoredPosition = originalAnchoredPos;
        draggingShape = null;
        lastGridPos = new Vector2Int(-1, -1);
    }
}