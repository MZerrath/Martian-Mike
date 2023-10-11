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

    public override void _Ready()
    {
        _animatedSprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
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
            GD.Print("Velocity: " + Velocity);
        }

        if (Input.IsActionJustPressed("jump") && IsOnFloor())
        {
            _vector.Y = -_jumpForce;
        }

        _direction = Input.GetAxis("moveLeft", "moveRight");
        _vector.X = _direction * _speed;
        Velocity = _vector;


        MoveAndSlide();
    }
}
