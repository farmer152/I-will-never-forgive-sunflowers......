using Godot;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Numerics;
using Vector2 = Godot.Vector2;
[GlobalClass]
public partial class Main : Node2D
{
    private int _sunPower = 100;
    [Export] private Label _counterLabel;
    private bool _isPlacingPlant = false;
    private System.Collections.Generic.List<Vector2> _occupiedCells = new();
    [Export] public PackedScene SunflowerTemplate;
    [Export] public PackedScene PeashooterTemplate;
    [Export] private Node2D PointA;
    [Export] private Node2D PointB;
    [Export] private Sprite2D _plantPreview;
    [Export] public PackedScene ZombieTemplate;
    [Export] public Texture2D SunflowerIcon;
    [Export] public Texture2D PeashooterIcon;
    private float _spawnX = 1200.0f;
    private PackedScene _currentSelectedPlant;
    private object newplant;


    public override void _Ready()
    {
        var cardButton1 = GetNode<Button>("CanvasLayer/VBoxContainer/SunflowerCard");
        var cardButton2 = GetNode<Button>("CanvasLayer/VBoxContainer/PeashooterCard");
        cardButton1.Pressed += OnSunflowerCardPressed;
        cardButton2.Pressed += OnPeashootCardPressed;
        UpdateUI();
        GD.Print("哦牛批！");
        _plantPreview.Visible = false;
        GetNode<Timer>("ZombieTimer").Timeout += SpawnZombie;
    }
    private bool IfNotInRect(Vector2 x, Vector2 A, Vector2 B)
    => x.X < A.X || x.X > B.X || x.Y < A.Y || x.Y > B.Y;
    public override void _Process(double delta)
    {
        if (_isPlacingPlant)
        {
            UpdatePreviewPosition();
        }
    }
    public override void _Input(InputEvent @event)
    {
        if (_isPlacingPlant && @event is InputEventMouseButton mouseEvent && mouseEvent.Pressed && mouseEvent.ButtonIndex == MouseButton.Left)
        {
            PlacePlant(mouseEvent.Position);
        }
    }
    private void SpawnZombie()
    {
        GD.Print("计时器到时，准备生成僵尸！");
        Zombie zombie = ZombieTemplate.Instantiate<Zombie>();
        float[] rows = { 152, 252, 352, 452, 552 };
        float randomY = rows[GD.Randi() % rows.Length];

        zombie.Position = new Vector2(_spawnX, randomY);
        AddChild(zombie);

    }
    private void PlacePlant(Vector2 Position)
    {
        if (IfNotInRect(Position, PointA.Position, PointB.Position)) return;

        float cellSize = 100.0f;
        float gridX = Mathf.Floor(Position.X / cellSize) * cellSize + (cellSize / 2);
        float gridY = Mathf.Floor(Position.Y / cellSize) * cellSize + (cellSize / 2);

        Vector2 snappedPosition = new Vector2(gridX, gridY);
        if (_occupiedCells.Contains(snappedPosition))
        {
            GD.Print("fuck you!");
            return;
        }
        _sunPower -= (_currentSelectedPlant == SunflowerTemplate) ? 50 : 100;
        UpdateUI();

        var newPlant = _currentSelectedPlant.Instantiate<Plant>();
        newPlant.Position += snappedPosition;
        newPlant.OnPlantDied += OnplantRemoved;
        AddChild(newPlant);

        _occupiedCells.Add(snappedPosition);
        _isPlacingPlant = false;
        _plantPreview.Visible = false;
        GD.Print("种植成功");

    }
    public void OnSunflowerCardPressed()
    {
        if (_sunPower >= 50)
        {
            _isPlacingPlant = true;
            _currentSelectedPlant = SunflowerTemplate;
            _plantPreview.Texture = SunflowerIcon;
        }
    }
    public void OnPeashootCardPressed()
    {
        if (_sunPower >= 100)
        {
            _isPlacingPlant = true;
            _currentSelectedPlant = PeashooterTemplate;
            _plantPreview.Texture = PeashooterIcon;
        }
    }
    private void OnplantRemoved(Vector2 pos)
    {
        if (_occupiedCells.Contains(pos))
        {
            _occupiedCells.Remove(pos);
        }
    }
    public void AddSun(int amount)
    {
        _sunPower += amount;
        UpdateUI();
    }
    private void UpdateUI()
    {
        _counterLabel.Text = _sunPower.ToString();
    }
    private void UpdatePreviewPosition()
    {
        Vector2 mousePos = GetViewport().GetMousePosition();
        if (IfNotInRect(mousePos, PointA.Position, PointB.Position))
        {
            _plantPreview.Visible = false;
            return;
        }
        _plantPreview.Visible = true;
        float cellSize = 100.0f;
        float gridX = Mathf.Floor(mousePos.X / cellSize) * cellSize + (cellSize / 2);
        float gridY = Mathf.Floor(mousePos.Y / cellSize) * cellSize + (cellSize / 2);
        Vector2 snappedPos = new Vector2(gridX, gridY);
        _plantPreview.Position = snappedPos;

    }
}
