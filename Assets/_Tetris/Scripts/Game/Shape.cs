using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class Shape : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler, IPointerDownHandler
{
    [SerializeField] private Sprite blockSprite;
    [SerializeField] private InputController inputController;

    private ShapeData _data;
    private List<Vector2Int> currentBlocks = new ();
    private List<Image> blockImages = new ();
    private float _normalCellSize;
    private int rotationStage = 0;
    private bool isDragging;
    public int BlockCount => _data.blockCount;
    public RectTransform RectTransform => GetComponent<RectTransform>();
    public IEnumerable<Vector2Int> CurrentBlocks => currentBlocks;
    public Color Color => _data.color;
    public int RotationStage => rotationStage;

    private void Awake()
    {
        if (inputController == null)
            inputController = FindAnyObjectByType<InputController>();
    }
    public void OnPointerDown(PointerEventData eventData)
    {
        isDragging = false; 
    }
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (TetrisManager.Instance.CurrentState != TetrisManager.GameState.Playing) return;
        isDragging = true; 
        if (inputController != null)
            inputController.OnBeginDrag(this, eventData);
    }
    public void OnDrag(PointerEventData eventData)
    {
        if (inputController != null)
            inputController.OnDrag(eventData);
    }
    public void OnEndDrag(PointerEventData eventData)
    {
        if (inputController != null)
            inputController.OnEndDrag(eventData);
        isDragging = false;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (isDragging)
            return;
        inputController.OnClick(this, eventData);
    }

    public void Initialize(ShapeData data, float cellSize)
    {
        _data = data;
        _normalCellSize = cellSize;
        currentBlocks = data.GetNormalizedBlocks();
        BuildVisuals(cellSize);
    }

    private void BuildVisuals(float cellSize)
    {
        foreach (Image img in blockImages)
            if (img != null) Destroy(img.gameObject);
        blockImages.Clear();
        if (cellSize <= 0) return;
        float minX = float.MaxValue, minY = float.MaxValue,
              maxX = float.MinValue, maxY = float.MinValue;
        foreach (Vector2Int b in currentBlocks)
        {
            if (b.x < minX) minX = b.x;
            if (b.y < minY) minY = b.y;
            if (b.x > maxX) maxX = b.x;
            if (b.y > maxY) maxY = b.y;
        }
        float pivotX = (minX + maxX) * 0.5f, 
              pivotY = (minY + maxY) * 0.5f,
              spacingFactor = 1.085f;
        foreach (Vector2Int pos in currentBlocks)
        {
            GameObject go = new GameObject("Block", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(transform, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0, 0);
            rt.pivot = new Vector2(0, 0);
            rt.sizeDelta = new Vector2(cellSize, cellSize);
            rt.anchoredPosition = new Vector2((pos.x - pivotX) * cellSize * spacingFactor, (pos.y - pivotY) * cellSize * spacingFactor);
            Image img = go.GetComponent<Image>();
            img.sprite = blockSprite;
            img.color = _data.color;
            blockImages.Add(img);
        }
    }

    public void SetAlpha(float alpha)
    {
        foreach (Image img in blockImages)
        {
            Color c = img.color; 
            c.a = alpha; 
            img.color = c;
        }
    }
    public Vector2 GetCenterOffset()
    {
        float minX = float.MaxValue, minY = float.MaxValue,
              maxX = float.MinValue, maxY = float.MinValue;
        foreach (Vector2Int b in currentBlocks)
        {
            if (b.x < minX) minX = b.x;
            if (b.y < minY) minY = b.y;
            if (b.x > maxX) maxX = b.x;
            if (b.y > maxY) maxY = b.y;
        }
        return new Vector2((minX + maxX) / 2f, (minY + maxY) / 2f);
    }

    public void Rotate()
    {
        rotationStage = (rotationStage + 1) % 4;
        float savedScale = RectTransform.localScale.x;
        List<Vector2Int> rotated = new ();
        foreach (Vector2Int b in currentBlocks)
            rotated.Add(new Vector2Int(b.y, -b.x));
        int minX = int.MaxValue, minY = int.MaxValue,
            maxX = 0, maxY = 0;
        foreach (Vector2Int b in rotated)
        {
            if (b.x < minX) minX = b.x;
            if (b.y < minY) minY = b.y;
        }
        for (int i = 0; i < rotated.Count; i++)
            rotated[i] = new Vector2Int(rotated[i].x - minX, rotated[i].y - minY);
                currentBlocks = rotated;
        foreach (Vector2Int b in currentBlocks)
        {
            if (b.x > maxX) maxX = b.x;
            if (b.y > maxY) maxY = b.y;
        }
        _data.width = maxX + 1;
        _data.height = maxY + 1;
        BuildVisuals(_normalCellSize); 
        RectTransform.localScale = Vector3.one * savedScale;
    }

    public void Rotate(int times)
    {
        for (int i = 0; i < times; i++) Rotate();
    }

    public void FitToSlot(RectTransform slotRect)
    {
        if (slotRect == null || _normalCellSize <= 0) return;
        float minX = float.MaxValue, minY = float.MaxValue;
        float maxX = float.MinValue, maxY = float.MinValue;
        foreach (Vector2Int b in currentBlocks)
        {
            float bx = b.x * _normalCellSize * 1.085f;
            float by = b.y * _normalCellSize * 1.085f;
            if (bx < minX) minX = bx;
            if (by < minY) minY = by;
            if (bx > maxX) maxX = bx;
            if (by > maxY) maxY = by;
        }
        float shapeW = maxX - minX + _normalCellSize;
        float shapeH = maxY - minY + _normalCellSize;
        float slotW = slotRect.rect.width;
        float slotH = slotRect.rect.height;
        float scale = Mathf.Min(slotW / shapeW, slotH / shapeH) * 0.9f;
        scale = Mathf.Clamp(scale, 0.1f, 1f);

        RectTransform.localScale = Vector3.one * scale;
    }
    public void SetNormalSize()
    {
        RectTransform.localScale = Vector3.one;
    }
}