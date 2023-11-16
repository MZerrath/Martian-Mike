using Godot;
using System;

public partial class Exit : Area2D
{
    AnimatedSprite2D animatedSprite;

    public override void _Ready()
    {
        animatedSprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
    }

    public void Animate()
    {
        animatedSprite.Play("default");
    }
}
