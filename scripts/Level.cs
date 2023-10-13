using Godot;
// This namespace is used for using the Godot Arrays, rather than the System Arrays.
using Godot.Collections;

public partial class Level : Node2D
{
	private Marker2D _startPosition;
	private Player _player;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_player = GetNode<Player>("Player");
		_startPosition = GetNode<Marker2D>("StartPosition");

		Array<Node> traps = GetTree().GetNodesInGroup("traps");
		
		foreach (Node trap in traps)
		{
			// Note: This is yet another workaround to make work in C#; you have to convert Nodes into Trap type,
			// even if the Nodes themselves are Traps!
			Trap trapSignaller = trap as Trap;
			trapSignaller.TouchedPlayer += OnTrapTouchedPlayer;
		}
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
            ResetPlayer();
        }
	}

	private void OnTrapTouchedPlayer()
	{
		ResetPlayer();
	}

	private void ResetPlayer()
	{
        _player.Velocity = Vector2.Zero;
        _player.GlobalPosition = _startPosition.GlobalPosition;
    }
}
