using Godot;
using System;

public partial class WinScreen : Control
{

    private void OnButtonPressed()
    {
        GetTree().ChangeSceneToFile("res://scenes/level.tscn");
    }
}
