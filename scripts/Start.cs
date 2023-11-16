using Godot;
using System;

public partial class Start : StaticBody2D
{
    Marker2D spawnPosition;

    public override void _Ready()
    {
        spawnPosition = GetNode<Marker2D>("SpawnPosition");
    }

    public Vector2 GetSpawnPosition()
    {
        return spawnPosition.GlobalPosition;
    }

}
