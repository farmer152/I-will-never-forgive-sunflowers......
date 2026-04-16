using Godot;
using System;
[GlobalClass]
public partial class Main : Node2D
{
    [Export] public PackedScene SunflowerTemplate;

    public override void _Input(InputEvent @event)
    {
        if (_isPlacingPlant && @event is InputEventMouseButton mouseEvent && mouseEvent.Pressed && mouseEvent.ButtonIndex == MouseButton.Left)
        {
            PlacePlant(mouseEvent.Position);
        }
    }
    private void PlacePlant(Vector2 position)
    {
        _sunPower -= 50;
        UpdateUI();

        Sunflower newPlant = SunflowerTemplate.Instantiate<Sunflower>();
        newPlant.Position = position;
        AddChild(newPlant);
        _isPlacingPlant = false;
        GD.Print("种植成功");

    }

    private int _sunPower = 50;
    [Export] private Label _counterLabel;
    private bool _isPlacingPlant = false;

    public override void _Ready()
    {
        var cardButton = GetNode<Button>("CanvasLayer/SunflowerCard");
        cardButton.Pressed += OnSunflowerCardPressed;
        UpdateUI();
        GD.Print("哦牛批！");
    }
    public void OnSunflowerCardPressed()
    {
        if (_sunPower >= 50)
        {
            _isPlacingPlant = true;
        }
        else
        {
            GD.Print("阳光不足");
        }
    }
    public void AddSun(int amount)
    {
        _sunPower += amount;
        UpdateUI();
    }
    private void UpdateUI()
    {
        _counterLabel.Text = $"Sun:{_sunPower}";
    }
}
