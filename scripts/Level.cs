using Godot;
// This namespace is used for using the Godot Arrays, rather than the System Arrays.
using Godot.Collections;

public partial class Level : Node2D
{
	[Export]
	PackedScene nextLevel = null;
	[Export]
	bool isFinalLevel = false;

	[Export]
	float levelEndPauseTime = 1.5f;
	[Export]
	int levelTime = 5;

	private Start _startPosition;
	private Exit _exit;
	private Area2D _deathZone;
	private Hud _hud;
	private UILayer _uiLayer;
    private int _timeLeft;
	private bool _playerWins = false;

    private Player _player = null;
	private Timer _timer = null;
	private AudioPlayer _audioPlayer;

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
	{
		_startPosition = GetNode<Start>("Start");
		_exit = GetNode<Exit>("Exit");
		_deathZone = GetNode<Area2D>("Deathzone");
		_hud = GetNode<Hud>("UILayer/HUD");
		_uiLayer = GetNode<UILayer>("UILayer");

        _player = (Player)GetTree().GetFirstNodeInGroup("player");

        if (_player != null)
        {
            _player.GlobalPosition = _startPosition.GetSpawnPosition();
        }

        Array<Node> traps = GetTree().GetNodesInGroup("traps");
		
		foreach (Node trap in traps)
		{
			// Note: This is yet another workaround to make work in C#; you have to convert Nodes into Trap type,
			// even if the Nodes themselves are Traps!
			Trap trapSignaller = trap as Trap;
			trapSignaller.TouchedPlayer += OnTrapTouchedPlayer;
		}

		_exit.BodyEntered += OnExitBodyEntered;
		_deathZone.BodyEntered += OnDeathzoneBodyEntered;

		_timeLeft = levelTime;
		_hud.SetTimeLabel(_timeLeft);

		_timer = new Timer();
		_timer.Name = "Level Timer";
		_timer.WaitTime = 1;
		_timer.Timeout += OnLevelTimerTimeout;
		AddChild(_timer);
		_timer.Start();

        _audioPlayer = GetNode<AudioPlayer>("/root/AudioPlayer");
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

	private void OnDeathzoneBodyEntered(Node2D body)
    {
		if (body is Player)
		{
			_audioPlayer.PlaySoundEffect("hurt");
            ResetPlayer();
        }
	}

	private void OnTrapTouchedPlayer()
	{
        _audioPlayer.PlaySoundEffect("hurt");
        ResetPlayer();
	}

	private void ResetPlayer()
	{
        _player.Velocity = Vector2.Zero;
        _player.GlobalPosition = _startPosition.GetSpawnPosition();
    }

	private async void OnExitBodyEntered(Node2D body)
	{
		if(body is Player)
		{
			if(isFinalLevel || (nextLevel != null))
			{
                _exit.Animate();
                _player.SetPlayerActiveFalse();
				_playerWins = true;
				await ToSignal(GetTree().CreateTimer(levelEndPauseTime), SceneTreeTimer.SignalName.Timeout);

				if (isFinalLevel)
				{
					_uiLayer.ShowWinScreen(true);
				}
				else
				{
                    GetTree().ChangeSceneToPacked(nextLevel);
                }
            }
		}
	}

	private void OnLevelTimerTimeout()
	{
		if (!_playerWins)
		{
            _timeLeft -= 1;
            _hud.SetTimeLabel(_timeLeft);

            if (_timeLeft < 0)
            {
                _audioPlayer.PlaySoundEffect("hurt");
                ResetPlayer();
                _timeLeft = levelTime;
                _hud.SetTimeLabel(_timeLeft);
            }
        }
	}
}
