using Godot;
using System;

public partial class Plant : StaticBody2D
{
    public Action<Vector2> OnPlantDied;
    [Export] public int MaxHealth = 100;
    protected int CurrentHealth;

    public override void _Ready()
    {
        CurrentHealth = MaxHealth;
    }
    public virtual void TakeDamage(int damage)
    {
        CurrentHealth -= damage;
        if (CurrentHealth <= 0)
        {
            OnPlantDied?.Invoke(GlobalPosition);
            Die();
        }
    }
    protected virtual void Die()
    {
        QueueFree();
    }
}
