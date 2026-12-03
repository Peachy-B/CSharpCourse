using System.Drawing;

namespace TetrominoDodge;

public enum TetrominoType
{
    I, O, T, S, Z, J, L
}

public class Tetromino
{
    public TetrominoType Type { get; }
    public Color BlockColor { get; }
    public PointF Position { get; set; }
    public PointF Velocity { get; set; }
    public Point[] Cells { get; }

    public Tetromino(TetrominoType type, PointF position, PointF velocity, int rotation = 0)
    {
        Type = type;
        Position = position;
        Velocity = velocity;
        BlockColor = GetColor(type);
        Cells = RotateCells(GetBaseCells(type), rotation);
    }

    private static Color GetColor(TetrominoType type) => type switch
    {
        TetrominoType.I => Color.Cyan,
        TetrominoType.O => Color.Yellow,
        TetrominoType.T => Color.MediumPurple,
        TetrominoType.S => Color.LimeGreen,
        TetrominoType.Z => Color.Crimson,
        TetrominoType.J => Color.DodgerBlue,
        TetrominoType.L => Color.DarkOrange,
        _ => Color.White
    };

    private static Point[] GetBaseCells(TetrominoType type) => type switch
    {
        TetrominoType.I => [new(-1, 0), new(0, 0), new(1, 0), new(2, 0)],
        TetrominoType.O => [new(0, 0), new(1, 0), new(0, 1), new(1, 1)],
        TetrominoType.T => [new(-1, 0), new(0, 0), new(1, 0), new(0, 1)],
        TetrominoType.S => [new(0, 0), new(1, 0), new(-1, 1), new(0, 1)],
        TetrominoType.Z => [new(-1, 0), new(0, 0), new(0, 1), new(1, 1)],
        TetrominoType.J => [new(-1, 0), new(0, 0), new(1, 0), new(1, 1)],
        TetrominoType.L => [new(-1, 0), new(0, 0), new(1, 0), new(-1, 1)],
        _ => [new(0, 0)]
    };

    private static Point[] RotateCells(Point[] baseCells, int rotation)
    {
        Point[] result = (Point[])baseCells.Clone();
        int turns = ((rotation % 4) + 4) % 4;
        for (int t = 0; t < turns; t++)
        {
            for (int i = 0; i < result.Length; i++)
            {
                result[i] = new Point(-result[i].Y, result[i].X);
            }
        }
        return result;
    }

    public void Update(float deltaTime)
    {
        Position = new PointF(
            Position.X + Velocity.X * deltaTime,
            Position.Y + Velocity.Y * deltaTime
        );
    }

    public IEnumerable<RectangleF> GetCellRects(float cellSize)
    {
        foreach (var cell in Cells)
        {
            float x = Position.X + cell.X * cellSize;
            float y = Position.Y + cell.Y * cellSize;
            yield return new RectangleF(x, y, cellSize, cellSize);
        }
    }

    public bool IsOutOfBounds(int width, int height, float margin)
    {
        return Position.X < -margin || Position.X > width + margin ||
               Position.Y < -margin || Position.Y > height + margin;
    }
}
