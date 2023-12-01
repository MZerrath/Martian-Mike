using Godot;
using System;

public partial class Player : CharacterBody2D
{
    // Export Variables
    [Export] private float _gravity = 400;
    [Export] private float _speed = 125;
    [Export] private float _jumpForce = 250;
    [Export] private float _terminalVelocity = 500;

    // Private Variables
    private Vector2 _vector = new Vector2();
    private float _direction = 0;
    private AnimatedSprite2D _animatedSprite;
    private bool _isActive = true;
    private AudioPlayer _audioPlayer;

    public override void _Ready()
    {
        _animatedSprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
        _audioPlayer = GetNode<AudioPlayer>("/root/AudioPlayer");
    }

    public override void _PhysicsProcess(double delta)
    {
        if (!IsOnFloor())
        {
            _vector = Velocity;
            _vector.Y += _gravity * (float)delta;
            Velocity = _vector;

            if (Velocity.Y > _terminalVelocity)
            {
                _vector.Y = _terminalVelocity;
                Velocity = _vector;
            }
        } else
        {
            _vector.Y = 0;
            Velocity = _vector;
        }

        if(_isActive)
        {
            if (Input.IsActionJustPressed("jump") && IsOnFloor())
            {
                Jump(_jumpForce);
            }

            _direction = Input.GetAxis("moveLeft", "moveRight");
        }

        if (_direction != 0)
        {
            _animatedSprite.FlipH = (_direction < 0);
        }

        _vector.X = _direction * _speed;
        Velocity = _vector;

        MoveAndSlide();

        UpdateAnimations(_direction);
    }

    public void Jump(float force)
    {
        _audioPlayer.PlaySoundEffect("jump");
        _vector.Y = -force;
        Velocity = _vector;
    }

    private void UpdateAnimations(float direction)
    {
        if (IsOnFloor())
        {
            if (direction == 0)
            {
                _animatedSprite.Play("idle");
            } else
            {
                _animatedSprite.Play("run");
            }
        }
        else
        {
            if (Velocity.Y < 0)
            {
                _animatedSprite.Play("jump");
            } else
            {
                _animatedSprite.Play("fall");
            }
        }
    }

    public void SetPlayerActiveFalse()
    {
        _direction = 0;
        _isActive = false;
    }
}
