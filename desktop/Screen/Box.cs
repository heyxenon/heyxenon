namespace Xenon;

// Box is a place on screen, in pixels.
record Box(int X, int Y, int Width, int Height)
{
    public (int X, int Y) Centre => (X + Width / 2, Y + Height / 2);
}
