using Godot;
using System;

public partial class WinScreen : Control
{

    private void OnButtonPressed()
    {
        GetTree().ChangeSceneToFile("res://scenes/start_menu.tscn");
    }
}
