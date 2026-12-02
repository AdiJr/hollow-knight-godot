using Godot;

namespace HollowKnight;

public partial class Knight : CharacterBody2D
{
    public const float Speed = 300.0f;
    public const float JumpVelocity = -400.0f;

    private readonly float _gravity =
        ProjectSettings.GetSetting("physics/2d/default_gravity").AsSingle();

    public override void _Ready()
    {
        var visual = GetNode<Polygon2D>("Visual");
        visual.Polygon = new Vector2[]
        {
            new(-20, -30),
            new(20, -30),
            new(20, 30),
            new(-20, 30),
        };
        visual.Color = new Color(1, 1, 1);
    }

    public override void _PhysicsProcess(double delta)
    {
        var velocity = Velocity;

        // Pull down every frame while in the air.
        if (!IsOnFloor())
            velocity.Y += _gravity * (float)delta;

        // Jump only from the ground. Negative Y is up.
        if (Input.IsActionJustPressed("ui_accept") && IsOnFloor())
            velocity.Y = JumpVelocity;

        // -1 for left, 0 for none, 1 for right.
        var direction = Input.GetAxis("ui_left", "ui_right");
        velocity.X = direction != 0
            ? direction * Speed
            : Mathf.MoveToward(velocity.X, 0, Speed);

        Velocity = velocity;
        MoveAndSlide();
        KeepInsideWindow();
    }

    private static readonly Vector2 HalfSize = new(20, 30);

    private void KeepInsideWindow()
    {
        var (x, y) = GetViewportRect().Size;
        var position = GlobalPosition;

        position.X = Mathf.Clamp(position.X, HalfSize.X, x - HalfSize.X);
        position.Y = Mathf.Clamp(position.Y, HalfSize.Y, y - HalfSize.Y);

        GlobalPosition = position;
    }
}