using Godot;

public class TransformData
{
    public Vector2 Position;
    public float Rotation;
    public Vector2 Scale;
    public Color Modulate;
    public float Skew;
}

public class ImpactOffsetData
{
    public Vector2 Scale { get; set; } = Vector2.One;
    public float Rotation { get; set; } = 0f;
    public Color ModulateMultiplier { get; set; } = new Color(1f, 1f, 1f, 1f);
}
