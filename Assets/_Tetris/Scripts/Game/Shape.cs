using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class Shape : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private Sprite blockSprite;
    [SerializeField] private InputController dragController;

    private ShapeData _data;
    private List<Vector2Int> currentBlocks = new ();
    private List<Image> blockImages = new ();
    public int BlockCount => _data.blockCount;
    public RectTransform RectTransform => GetComponent<RectTransform>();
    public IEnumerable<Vector2Int> CurrentBlocks => currentBlocks;
    public Color Color => _data.color;

    private void Awake()
    {
        if (dragController == null)
            dragController = FindAnyObjectByType<InputController>();
    }
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (dragController != null)
            dragController.OnBeginDrag(this, eventData);
    }
    public void OnDrag(PointerEventData eventData)
    {
        if (dragController != null)
            dragController.OnDrag(eventData);
    }
    public void OnEndDrag(PointerEventData eventData)
    {
        if (dragController != null)
            dragController.OnEndDrag(eventData);
    }

    public void Initialize(ShapeData data, float cellSize)
    {
        _data = data;
        currentBlocks = data.GetNormalizedBlocks();
        BuildVisuals(cellSize);
    }

    private void BuildVisuals(float cellSize)
    {
        foreach (var img in blockImages)
            if (img != null) Destroy(img.gameObject);
        blockImages.Clear();

        if (cellSize <= 0) return;
        float minX = float.MaxValue, minY = float.MaxValue;
        float maxX = float.MinValue, maxY = float.MinValue;
        foreach (var b in currentBlocks)
        {
            if (b.x < minX) minX = b.x;
            if (b.y < minY) minY = b.y;
            if (b.x > maxX) maxX = b.x;
            if (b.y > maxY) maxY = b.y;
        }
        float pivotX = (minX + maxX) * 0.5f;
        float pivotY = (minY + maxY) * 0.5f;

        float spacingFactor = 1.085f;
        foreach (var pos in currentBlocks)
        {
            var go = new GameObject("Block", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(transform, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0, 0);
            rt.pivot = new Vector2(0, 0);
            rt.sizeDelta = new Vector2(cellSize, cellSize);
            rt.anchoredPosition = new Vector2((pos.x - pivotX) * cellSize * spacingFactor, (pos.y - pivotY) * cellSize * spacingFactor);
            var img = go.GetComponent<Image>();
            img.sprite = blockSprite;
            img.color = _data.color;
            blockImages.Add(img);
        }
    }
    public void SetAlpha(float alpha)
    {
        foreach (var img in blockImages)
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
        foreach (var b in currentBlocks)
        {
            if (b.x < minX) minX = b.x;
            if (b.y < minY) minY = b.y;
            if (b.x > maxX) maxX = b.x;
            if (b.y > maxY) maxY = b.y;
        }
        return new Vector2((minX + maxX) / 2f, (minY + maxY) / 2f);
    }
}