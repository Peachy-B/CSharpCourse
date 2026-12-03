using System.Drawing;

namespace TetrominoDodge;

public class Player
{
    public PointF Position { get; set; }
    public float Radius { get; } = 10f;
    public float Speed { get; } = 320f;

    public Player(float startX, float startY)
    {
        Position = new PointF(startX, startY);
    }

    public void Move(float dx, float dy, float deltaTime, int boundsWidth, int boundsHeight)
    {
        if (dx != 0 && dy != 0)
        {
            float invSqrt2 = 0.70710678f;
            dx *= invSqrt2;
            dy *= invSqrt2;
        }

        float newX = Math.Clamp(Position.X + dx * Speed * deltaTime, Radius, boundsWidth - Radius);
        float newY = Math.Clamp(Position.Y + dy * Speed * deltaTime, Radius, boundsHeight - Radius);
        Position = new PointF(newX, newY);
    }

    public bool Intersects(RectangleF rect)
    {
        float closestX = Math.Clamp(Position.X, rect.Left, rect.Right);
        float closestY = Math.Clamp(Position.Y, rect.Top, rect.Bottom);

        float distX = Position.X - closestX;
        float distY = Position.Y - closestY;

        return (distX * distX + distY * distY) < (Radius * Radius);
    }
}
