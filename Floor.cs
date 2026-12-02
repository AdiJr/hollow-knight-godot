using Godot;

namespace HollowKnight;

public partial class Floor : StaticBody2D
{
    public override void _Ready()
    {
        var visual = GetNode<Polygon2D>("Visual");
        visual.Polygon =
        [
            new Vector2(-576, -20),
            new Vector2(576, -20),
            new Vector2(576, 20),
            new Vector2(-576, 20)
        ];
        visual.Color = new Color(0.9f, 0.45f, 0.2f);
    }
}