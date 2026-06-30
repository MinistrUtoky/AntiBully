using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class BoardCell : MonoBehaviour
{
    [SerializeField] private Image cellImage;
    private Color defaultColor;
    private Color beforeHighlight;

    public Vector2Int GridPosition { get; private set; }
    public bool IsOccupied { get; private set; }
    public RectTransform RectTransform => GetComponent<RectTransform>();

    public void Initialize(Vector2Int pos, Color emptyCol)
    {
        GridPosition = pos;
        IsOccupied = false;
        defaultColor = emptyCol;
        cellImage.color = defaultColor;
    }

    public void Fill(Color color)
    {
        IsOccupied = true;
        cellImage.color = color;
        beforeHighlight = color;
    }

    public void Clear()
    {
        IsOccupied = false;
        cellImage.color = defaultColor;
    }

    public void SetHighlight(Color color)
    {
        if (!IsOccupied)
        {
            cellImage.color = color;
        }
    }

    public void RemoveHighlight() => cellImage.color = IsOccupied ? beforeHighlight : defaultColor;
}