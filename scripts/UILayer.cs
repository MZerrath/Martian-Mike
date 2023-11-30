using Godot;
using System;

public partial class UILayer : CanvasLayer
{
    [Export]
    WinScreen _winScreen;
    public void ShowWinScreen(bool flag)
    {
        _winScreen.Visible = flag;
    }
}
