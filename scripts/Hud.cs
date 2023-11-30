using Godot;
using System;

public partial class Hud : Control
{
    Label timeLabel;

    public override void _Ready()
    {
        timeLabel = GetNode<Label>("TimeLabel");
    }

    public void SetTimeLabel(int value)
    {
        timeLabel.Text = "TIME: " + value.ToString();
    }

}
