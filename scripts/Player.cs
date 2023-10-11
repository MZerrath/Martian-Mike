using Godot;
using System;

public partial class Player : CharacterBody2D
{
    private AnimatedSprite2D _animatedSprite;

    public override void _Ready()
    {
        _animatedSprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
    }

    public override void _Process(double delta)
    {
        if (Input.IsActionJustPressed("moveRight"))
        {
            _animatedSprite.Play("run");
        }
    }
}
