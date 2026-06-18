using UnityEngine;

public class ShapeSpawner : MonoBehaviour
{
    [SerializeField] private ShapeStorageScriptable shapeStorage;
    [SerializeField] private LevelScriptable config;
    [SerializeField] private GameObject shapeBase;

    private int setsSinceLastLine = 0;

    public void Reset()
    {
        setsSinceLastLine = 0;
    }

    public Shape[] GenerateShapes(int count)
    {
        Shape[] shapes = new Shape[count];
        bool includeGuaranteedLine = (setsSinceLastLine >= config.guaranteedLineEveryNSets);

        for (int i = 0; i < count; i++)
        {
            ShapeData data = SelectRandomShape(includeGuaranteedLine && i == 0);
            shapes[i] = CreateShapeInstance(data);

            if (data.isLine)
                includeGuaranteedLine = false;
        }

        if (!includeGuaranteedLine)
            setsSinceLastLine++;
        else
            setsSinceLastLine = 0;

        return shapes;
    }

    private ShapeData SelectRandomShape(bool forceLine)
    {
        if (forceLine)
        {
            var lineShapes = shapeStorage.GetLineShapes();
            return lineShapes[Random.Range(0, lineShapes.Count)];
        }
        float roll = Random.value;
        if (roll < config.simpleShapeChance) return GetRandomByBlockCount(1, 3);
        else if (roll < config.simpleShapeChance + config.mediumShapeChance)
            return GetRandomByBlockCount(4, 6);
        else return GetRandomByBlockCount(7, 15);
    }

    private ShapeData GetRandomByBlockCount(int min, int max)
    {
        var filtered = shapeStorage.allShapes.FindAll(s => s.blockCount >= min && s.blockCount <= max);
        if (filtered.Count == 0)
            return shapeStorage.allShapes[Random.Range(0, shapeStorage.allShapes.Count)];

        return filtered[Random.Range(0, filtered.Count)];
    }

    private Shape CreateShapeInstance(ShapeData data)
    {
        GameObject obj = Instantiate(shapeBase);
        obj.name = $"Shape_{data.shapeName}";
        Shape shape = obj.GetComponent<Shape>();
        shape.Initialize(data);
        return shape;
    }
}