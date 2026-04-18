using Godot;
using System;
using System.Collections.Generic;
public partial class ZombieDirector : Node
{
    public Action<float, int> OnSpawnRequested;
    public Action OnHugeWaveWarning;

    private List<ZombieWave> _waves = new()
    {
        new ZombieWave{Count  =3 ,Interval=5.0f,PauseAfter=10.0f,AllowedTypes = new int[]{0}},
        new ZombieWave{Count  =7 ,Interval=3.0f,PauseAfter=15.0f,AllowedTypes = new int[]{0,1}},
        new ZombieWave{Count  =15 ,Interval=1.0f,PauseAfter=20.0f,AllowedTypes = new int[]{0,1,2}},
    };
    private float[] rows = { 152, 252, 352, 452, 552 };
    private int _currentWaveIndex = 0;
    public void StartDirector()
    {
        ProcessWaves();
    }
    private async void ProcessWaves()
    {
        if (_currentWaveIndex >= _waves.Count) return;

        ZombieWave wave = _waves[_currentWaveIndex];
    }


}
public class ZombieWave
{
    public int Count;
    public float Interval;
    public float PauseAfter;
    public int[] AllowedTypes;
}