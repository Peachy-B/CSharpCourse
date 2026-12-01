namespace Platformer;

public class Player
{
    public float X { get; set; }
    public float Y { get; set; }
    public float VelocityX { get; set; }
    public float VelocityY { get; set; }
    public bool IsGrounded { get; set; }

    public int GridX => (int)MathF.Round(X);
    public int GridY => (int)MathF.Floor(Y);

    public void Reset(float startX, float startY)
    {
        X = startX;
        Y = startY;
        VelocityX = 0f;
        VelocityY = 0f;
        IsGrounded = false;
    }
}
