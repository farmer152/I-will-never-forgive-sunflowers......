using Godot;
using System;

public partial class Zombie : Area2D
{
    [Export] public float Speed = 50.0f;
    [Export] public int Health = 200;
    [Export] public RayCast2D _ray;
    [Export] public Timer _timer;
    private bool _isDead = false;
    private bool _isEating = false;

    public override void _Ready()
    {
        _timer.Timeout += OnAttackTimerTimeout;
    }

    public override void _Process(double delta)
    {
        if (_isDead) return;
        if (_ray.IsColliding())
        {
            if (!_isEating)
            {
                StartEating();
            }
        }
        else
        {
            if (_isEating)
            {
                _isEating = false;
                _timer.Stop();
            }
            Position += Vector2.Left * Speed * (float)delta;
        }

    }
    public void TakeDamage(int amount)
    {
        Health -= amount;
        Modulate = new Color(10, 10, 10);
        GetTree().CreateTimer(0.1f).Timeout += () => Modulate = new Color(1, 1, 1);
        if (Health <= 0)
        {
            Die();
        }
    }
    private void Die()
    {
        _isDead = true;
        QueueFree();
    }
    private void StartEating()
    {
        _isEating = true;
        _timer.Start();
    }
    private void OnAttackTimerTimeout()
    {
        if (_ray.IsColliding())
        {
            var target = _ray.GetCollider();
            if (target.HasMethod("TakeDamage"))
            {
                target.Call("TakeDamage", 20);
            }
        }
    }
}
