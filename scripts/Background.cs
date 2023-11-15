using Godot;
using System;

public partial class Background : ParallaxBackground
{
    [Export]
    CompressedTexture2D backgroundTexture;
    [Export]
    float scrollSpeed = 15;

    Sprite2D background;

    Sprite2D backgroundCopy = new Sprite2D();
    Rect2 backgroundRect = new Rect2 ();
    Vector2 backgroundPosition = new Vector2 ();
    Vector2 backgroundLimit = new Vector2 (64, 64);

    public override void _Ready()
    {
        background = GetNode<Sprite2D>("ParallaxLayer/Sprite2D");
        background.Texture = backgroundTexture;
    }

    // Note to self: When making changes to multilayered structs like this, make copies from the outside in,
    // make changes to the center, then put it all back together; think of it like matryoshka dolls
    public override void _Process(double delta)
    {
        backgroundCopy = background;
        backgroundRect = backgroundCopy.RegionRect;
        backgroundPosition = backgroundRect.Position;
        backgroundPosition.X += scrollSpeed * (float)delta;
        backgroundPosition.Y += scrollSpeed * (float)delta;
        backgroundRect.Position = backgroundPosition;
        backgroundCopy.RegionRect = backgroundRect;
        background = backgroundCopy;

        if (background.RegionRect.Position >= backgroundLimit)
        {
            backgroundPosition = Vector2.Zero;
            backgroundRect.Position = backgroundPosition;
            backgroundCopy.RegionRect = backgroundRect;
            background = backgroundCopy;
        }
    }
}
