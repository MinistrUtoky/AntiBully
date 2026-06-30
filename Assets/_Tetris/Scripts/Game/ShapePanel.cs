using UnityEngine;
using UnityEngine.UI;

public class ShapePanel : MonoBehaviour
{
    [SerializeField] private Transform[] shapeSlots;

    private Shape[] currentShapes;

    public void SetShapes(Shape[] shapes)
    {
        if (currentShapes != null)
            foreach (Shape shape in currentShapes)
                if (shape != null)
                    Destroy(shape.gameObject);
        currentShapes = new Shape[shapeSlots.Length];
        int count = Mathf.Min(shapes.Length, shapeSlots.Length);
        for (int i = 0; i < count; i++)
        {
            currentShapes[i] = shapes[i];
            shapes[i].transform.SetParent(shapeSlots[i], false);
            shapes[i].transform.localPosition = Vector3.zero;
            LayoutRebuilder.ForceRebuildLayoutImmediate(shapeSlots[i] as RectTransform);
            shapes[i].FitToSlot(shapeSlots[i] as RectTransform);
        }
        for (int i = count; i < shapes.Length; i++)
            Destroy(shapes[i].gameObject);
    }

    public void RemoveShape(Shape shape)
    {
        for (int i = 0; i < currentShapes.Length; i++)
            if (currentShapes[i] == shape)
            {
                Destroy(shape.gameObject);
                currentShapes[i] = null;
                break;
            }
    }

    public bool HasAvailableShapes()
    {
        if (currentShapes == null) return false;
        foreach (Shape shape in currentShapes)
            if (shape != null) return true;
        return false;
    }

    public Shape[] GetAvailableShapes()
    {
        if (currentShapes == null) return new Shape[0];
        return currentShapes;
    }
}