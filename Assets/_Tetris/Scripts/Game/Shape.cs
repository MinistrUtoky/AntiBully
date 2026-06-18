using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class Shape : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public ShapeData Data { get; private set; }
    public int BlockCount => Data.blockCount;

    private List<Vector2Int> currentBlocks = new List<Vector2Int>();
    private List<Image> blockImages = new List<Image>();

    [SerializeField] private Sprite blockSprite;
    [SerializeField] private InputController dragController;
    public RectTransform RectTransform => GetComponent<RectTransform>();

    public List<Vector2Int> CurrentBlocks => currentBlocks;
    public Color Color => Data.color;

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
    public void Initialize(ShapeData data)
    {
        Data = data;
        currentBlocks = data.GetNormalizedBlocks();
        BuildVisuals();
    }

    private void BuildVisuals()
    {
        foreach (var img in blockImages)
            if (img != null) Destroy(img.gameObject);
        blockImages.Clear();

        float centerX = 0f, centerY = 0f;
        foreach (var b in currentBlocks) { centerX += b.x; centerY += b.y; }
        centerX /= currentBlocks.Count;
        centerY /= currentBlocks.Count;

        foreach (var pos in currentBlocks)
        {
            GameObject go = new GameObject($"Block_{pos.x}_{pos.y}", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(transform, false);

            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(RectTransform.rect.width, RectTransform.rect.height);
            rt.anchoredPosition = new Vector2(
                (pos.x - centerX) * RectTransform.rect.width * 1.085f * 8f / dragController.CellWidth,
                (pos.y - centerY) * RectTransform.rect.height * 1.085f * 8f / dragController.CellHeight
            );

            Image img = go.GetComponent<Image>();
            img.sprite = blockSprite;
            img.color = Data.color;
            blockImages.Add(img);
        }
    }
    public void Rotate()
    {
        List<Vector2Int> rotated = new List<Vector2Int>(currentBlocks.Count);
        foreach (var b in currentBlocks)
            rotated.Add(new Vector2Int(b.y, -b.x));

        int minX = int.MaxValue, minY = int.MaxValue;
        foreach (var b in rotated)
        {
            if (b.x < minX) minX = b.x;
            if (b.y < minY) minY = b.y;
        }
        for (int i = 0; i < rotated.Count; i++)
            rotated[i] = new Vector2Int(rotated[i].x - minX, rotated[i].y - minY);

        currentBlocks = rotated;
        BuildVisuals();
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

    public void SetBlockSize(float pxSize)
    {
        float centerX = 0f, centerY = 0f;
        foreach (var b in currentBlocks) { centerX += b.x; centerY += b.y; }
        centerX /= currentBlocks.Count;
        centerY /= currentBlocks.Count;
        for (int i = 0; i < blockImages.Count; i++)
        {
            RectTransform rt = blockImages[i].rectTransform;
            rt.sizeDelta = new Vector2(pxSize, pxSize);
        }
        BuildVisuals();
        foreach (var img in blockImages)
        {
            RectTransform rt = img.rectTransform;
            Vector2 pos = rt.anchoredPosition;
            float scale = pxSize / 40f; 
            rt.sizeDelta = new Vector2(pxSize, pxSize);
            rt.anchoredPosition = pos * (pxSize / 40f);
        }
    }
}