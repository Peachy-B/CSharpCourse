using System.Diagnostics;
using System.Drawing.Drawing2D;

namespace TetrominoDodge;

public class MainForm : Form
{
    private readonly GameEngine _engine;
    private readonly System.Windows.Forms.Timer _timer;
    private readonly Stopwatch _stopwatch;
    private long _lastTicks;

    private bool _up, _down, _left, _right;

    public MainForm()
    {
        Text = "Tetromino Dodge (.NET 9.0)";
        ClientSize = new Size(800, 600);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        DoubleBuffered = true;
        BackColor = Color.FromArgb(24, 24, 32);

        _engine = new GameEngine(ClientSize.Width, ClientSize.Height);
        _stopwatch = Stopwatch.StartNew();
        _lastTicks = _stopwatch.ElapsedTicks;

        _timer = new System.Windows.Forms.Timer { Interval = 16 };
        _timer.Tick += GameLoop;
        _timer.Start();

        KeyDown += OnKeyDown;
        KeyUp += OnKeyUp;
    }

    private void GameLoop(object? sender, EventArgs e)
    {
        long currentTicks = _stopwatch.ElapsedTicks;
        float deltaTime = (float)(currentTicks - _lastTicks) / Stopwatch.Frequency;
        _lastTicks = currentTicks;

        if (deltaTime > 0.05f) deltaTime = 0.05f;

        _engine.Update(deltaTime, _up, _down, _left, _right);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        // 격자 배경
        using (var gridPen = new Pen(Color.FromArgb(35, 35, 48), 1))
        {
            for (int x = 0; x < ClientSize.Width; x += 40)
                g.DrawLine(gridPen, x, 0, x, ClientSize.Height);
            for (int y = 0; y < ClientSize.Height; y += 40)
                g.DrawLine(gridPen, 0, y, ClientSize.Width, y);
        }

        // 테트리스 블록 그리기
        foreach (var block in _engine.Blocks)
        {
            using var brush = new SolidBrush(block.BlockColor);
            using var borderPen = new Pen(Color.FromArgb(20, 20, 25), 2f);

            foreach (var rect in block.GetCellRects(_engine.CellSize))
            {
                g.FillRectangle(brush, rect);
                g.DrawRectangle(borderPen, rect.X, rect.Y, rect.Width, rect.Height);
            }
        }

        // 플레이어 그리기
        var p = _engine.Player;
        float d = p.Radius * 2;
        using (var playerBrush = new SolidBrush(Color.White))
        using (var glowPen = new Pen(Color.DeepSkyBlue, 2.5f))
        {
            g.FillEllipse(playerBrush, p.Position.X - p.Radius, p.Position.Y - p.Radius, d, d);
            g.DrawEllipse(glowPen, p.Position.X - p.Radius, p.Position.Y - p.Radius, d, d);
        }

        // 생존 시간 UI
        using var font = new Font("Segoe UI", 14, FontStyle.Bold);
        g.DrawString($"Time: {_engine.SurvivalTime:F2}s", font, Brushes.White, 15, 15);

        // 게임 오버 화면
        if (_engine.IsGameOver)
        {
            using var overlayBrush = new SolidBrush(Color.FromArgb(170, 0, 0, 0));
            g.FillRectangle(overlayBrush, ClientRectangle);

            using var titleFont = new Font("Segoe UI", 32, FontStyle.Bold);
            using var subFont = new Font("Segoe UI", 14, FontStyle.Regular);

            string overText = "GAME OVER";
            string scoreText = $"생존 시간: {_engine.SurvivalTime:F2}초";
            string restartText = "R 키를 눌러 다시 시작";

            SizeF overSize = g.MeasureString(overText, titleFont);
            SizeF scoreSize = g.MeasureString(scoreText, subFont);
            SizeF restartSize = g.MeasureString(restartText, subFont);

            float cx = ClientSize.Width / 2f;
            float cy = ClientSize.Height / 2f;

            g.DrawString(overText, titleFont, Brushes.Crimson, cx - overSize.Width / 2, cy - 70);
            g.DrawString(scoreText, subFont, Brushes.White, cx - scoreSize.Width / 2, cy);
            g.DrawString(restartText, subFont, Brushes.LightGray, cx - restartSize.Width / 2, cy + 35);
        }
    }

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        switch (e.KeyCode)
        {
            case Keys.Up or Keys.W: _up = true; break;
            case Keys.Down or Keys.S: _down = true; break;
            case Keys.Left or Keys.A: _left = true; break;
            case Keys.Right or Keys.D: _right = true; break;
            case Keys.R when _engine.IsGameOver:
                _engine.Reset();
                break;
        }
    }

    private void OnKeyUp(object? sender, KeyEventArgs e)
    {
        switch (e.KeyCode)
        {
            case Keys.Up or Keys.W: _up = false; break;
            case Keys.Down or Keys.S: _down = false; break;
            case Keys.Left or Keys.A: _left = false; break;
            case Keys.Right or Keys.D: _right = false; break;
        }
    }
}
