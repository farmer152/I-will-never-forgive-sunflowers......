using Godot;
using System;

public partial class Sun : Area2D
{
    public override void _Ready()
    {
        Scale = Vector2.Zero;

        Tween birthtween = CreateTween();
        birthtween.TweenProperty(this, "scale", new Vector2(1.0f, 1.0f), 0.3f)
            .SetTrans(Tween.TransitionType.Back)
            .SetEase(Tween.EaseType.Out);

    }
    public override void _InputEvent(Viewport viewport, InputEvent @event, int shapeIdx)
    {
        if (@event is InputEventMouseButton mouseEvent && mouseEvent.Pressed && mouseEvent.ButtonIndex == MouseButton.Left)
        {
            Collect();
        }

    }
    private void Collect()
    {
        InputPickable = false;

        Tween tween = CreateTween();
        tween.TweenProperty(this, "position", new Vector2(0, 0), 0.5f)
        .SetTrans(Tween.TransitionType.Expo)
        .SetEase(Tween.EaseType.In);
        tween.Finished += () =>
        {
            var main = GetTree().Root.GetNode<Main>("Main");
            main.AddSun(25);
            QueueFree();
        };

        GD.Print("哦牛批");

    }
}


