using Godot;
using System;

public partial class Level : Node2D
{
	private Marker2D _startPosition;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_startPosition = GetNode<Marker2D>("StartPosition");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (Input.IsActionJustPressed("quit"))
		{
			GetTree().Quit();
		}
		else if (Input.IsActionJustPressed("reset"))
		{
			GetTree().ReloadCurrentScene();
		}
	}

	private void OnDeathzoneBodyEntered(Player body)
    {
		if (body is Player)
		{
            body.Velocity = Vector2.Zero;
            body.GlobalPosition = _startPosition.GlobalPosition;
        }
	}
}
