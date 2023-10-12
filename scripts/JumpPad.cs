using Godot;
using System;

public partial class JumpPad : Area2D
{
    [Export] private float _jumpForce = 300;

    private AnimatedSprite2D _animatedSprite;

    public override void _Ready()
    {
        _animatedSprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
    }

    private void OnBodyEntered(Player body)
    {
        if (!body.IsOnFloor())
        {
            _animatedSprite.Play("jump");
            body.Jump(_jumpForce);
        }
    }

}
