using Godot;
using System;

public partial class StartMenu : Control
{

    private void OnStartButtonPressed()
    {
        GetTree().ChangeSceneToFile("res://scenes/level.tscn");
    }

    private void OnQuitButtonPressed()
    {
        GetTree().Quit();
    }
}
