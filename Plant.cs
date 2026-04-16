using Godot;
using System;

public partial class Plant : Node2D
{
    [Export]
    public int MaxHealth = 100;
    protected int CurrentHealth;

    public override void _Ready()
    {
        CurrentHealth = MaxHealth;
        GD.Print("我要玩QQ飞车，我要玩QQ飞车");
     }
}
