using Godot;
using System;

public partial class Sunflower : Plant
{
    [Export]
    public PackedScene SunTemplate;

    [Export]
    public float ProductionInterval = 5.0f;

    private float _timer = 0.0f;

    public override void _Process(double delta)
    {
        _timer += (float)delta;

        if (_timer >= ProductionInterval)
        {
            ProduceSun();
            _timer = 0.0f;

        }
    }
    private void ProduceSun()
    {
        if (SunTemplate == null)
        {
            GD.PrintErr("错误！");
            return;
        }
        Node2D newSun = SunTemplate.Instantiate<Node2D>();
        newSun.Position = this.Position + new Vector2(40, 0);
        GetParent().AddChild(newSun);
    }
}
