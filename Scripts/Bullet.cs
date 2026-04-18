using Godot;
using System;

public partial class Bullet : Area2D
{
    [Export] public float Speed = 400;
    [Export] public int Damage = 20;

    public override void _Ready()
    {
        AreaEntered += OnAreaEntered;
    }

    public override void _Process(double delta)
    {
        Position += Vector2.Right * Speed * (float)delta;
        if (Position.X > 1200)
        {
            QueueFree();
        }
    }

    private void OnAreaEntered(Area2D area)
    {
        if (area is Zombie zombie)
        {
            zombie.TakeDamage(Damage);
            QueueFree();
        }
    }
}
