using Godot;
using System;

public partial class AudioPlayer : Node
{
    [Export]
    AudioStream hurt;
    [Export]
    AudioStream jump;

    public async void PlaySoundEffect(string soundEffectName)
    {
        AudioStream stream = null;

        switch (soundEffectName)
        {
            case "hurt":
                stream = hurt;
                break;
            case "jump":
                stream= jump;
                break;
            default:
                GD.Print("Invalid sound effect name: " + soundEffectName);
                break;
        }

        AudioStreamPlayer audioPlayer = new AudioStreamPlayer();
        audioPlayer.Stream = stream;
        audioPlayer.Name = "Sound Effects";

        AddChild(audioPlayer);

        audioPlayer.Play();


        await ToSignal(audioPlayer, AudioStreamPlayer.SignalName.Finished);
        audioPlayer.QueueFree();
        
        //Below works too, but Visual Studio will display a warning if you use it.
        //audioPlayer.Finished += () => audioPlayer.QueueFree();
    }
}
