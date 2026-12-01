namespace Platformer;

public class Platform
{
    public int X { get; }
    public int Y { get; }
    public int Width { get; }
    public bool IsMoving { get; }

    private readonly float _minX;
    private readonly float _maxX;
    private readonly float _speed;
    private float _currentX;
    private int _direction = 1;

    public int CurrentX => (int)MathF.Round(_currentX);

    public Platform(int x, int y, int width, bool isMoving = false, int moveRange = 0, float speed = 4f)
    {
        X = x;
        Y = y;
        Width = width;
        IsMoving = isMoving;
        _currentX = x;
        _minX = x;
        _maxX = x + moveRange;
        _speed = speed;
    }

    public float Update(float deltaTime)
    {
        if (!IsMoving) return 0f;

        float prevX = _currentX;
        _currentX += _speed * _direction * deltaTime;

        if (_currentX >= _maxX)
        {
            _currentX = _maxX;
            _direction = -1;
        }
        else if (_currentX <= _minX)
        {
            _currentX = _minX;
            _direction = 1;
        }

        return _currentX - prevX;
    }
}
