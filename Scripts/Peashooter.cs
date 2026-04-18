using Godot;
using System;

public partial class Peashooter : Plant
{
    [Export] public PackedScene BulletTemplate;
    [Export] public Timer timer;
    [Export] public RayCast2D rayCast2D;
    public override void _Ready()
    {
        timer.Timeout += Shoot;
    }
    private void Shoot()
    {
        if (rayCast2D.IsColliding())
        {
            GD.Print("发现僵尸，开火！");
            Bullet bullet = BulletTemplate.Instantiate<Bullet>();
            bullet.Position = this.Position + new Vector2(30, -10);
            GetParent().AddChild(bullet);
        }
    }

}
