using Godot;
using System;

public partial class Trap : Node2D
{
    //Signals
    [Signal] public delegate void TouchedPlayerEventHandler();

    private void OnArea2DBodyEntered(Player player)
    {
        if (player is Player)
        {
            EmitSignal(SignalName.TouchedPlayer);
        }
    }
}
