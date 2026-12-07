using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace NightWatch
{
    public enum GameState
    {
        Menu,
        Playing,
        Paused,
        GameOver
    }

    /// <summary>主窗体：窗口、输入、固定步长循环、状态机和截图。</summary>
    public sealed class GameForm : Form
    {
        private const int WinW = 960;
        private const int WinH = 640;
        private const int PixelW = 480;
        private const int PixelH = 320;
        private const double Step = 1.0 / 120.0;

        private readonly GameWorld world = new();
        private readonly GameRenderer renderer = new();
        private readonly System.Windows.Forms.Timer timer = new() { Interval = 15 };
        private readonly Stopwatch clock = Stopwatch.StartNew();
        private readonly HashSet<Keys> held = new();
        private readonly Bitmap pixel = new(PixelW, PixelH);

        private GameState state = GameState.Menu;
        private double lastTime;
        private double accumulator;

        public GameForm()
        {
            Text = "守夜人：最后一杯咖啡";
            ClientSize = new Size(WinW, WinH);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.Black;
            DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint
                     | ControlStyles.UserPaint
                     | ControlStyles.OptimizedDoubleBuffer
                     | ControlStyles.ResizeRedraw, true);
            KeyPreview = true;

            timer.Tick += (_, _) => Tick();
            Shown += (_, _) =>
            {
                lastTime = clock.Elapsed.TotalSeconds;
                timer.Start();
            };
        }

        private void Tick()
        {
            double now = clock.Elapsed.TotalSeconds;
            double dt = now - lastTime;
            lastTime = now;
            if (dt > 0.15) dt = 0.15;

            accumulator += dt;
            int steps = 0;
            while (accumulator >= Step && steps < 8)
            {
                UpdateGame((float)Step);
                accumulator -= Step;
                steps++;
            }
            if (steps == 8) accumulator = 0;

            Invalidate();
        }

        private void UpdateGame(float dt)
        {
            if (state != GameState.Playing) return;

            bool left = held.Contains(Keys.A) || held.Contains(Keys.Left);
            bool right = held.Contains(Keys.D) || held.Contains(Keys.Right);
            world.Update(dt, left, right);

            if (world.Energy <= 0f)
            {
                world.Finish();
                state = GameState.GameOver;
            }
        }

        private void StartGame()
        {
            world.Reset();
            state = GameState.Playing;
            accumulator = 0;
            lastTime = clock.Elapsed.TotalSeconds;
            held.Clear();
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x0100 || m.Msg == 0x0104)
            {
                HandleKeyDown((Keys)(int)m.WParam);
            }
            else if (m.Msg == 0x0101 || m.Msg == 0x0105)
            {
                held.Remove((Keys)(int)m.WParam);
            }
            base.WndProc(ref m);
        }

        private void HandleKeyDown(Keys key)
        {
            if (!held.Add(key)) return;

            if (key == Keys.F12)
            {
                SaveShot();
                return;
            }

            switch (state)
            {
                case GameState.Menu:
                    if (key == Keys.Enter || key == Keys.Space) StartGame();
                    break;
                case GameState.Playing:
                    if (key == Keys.Escape || key == Keys.P) state = GameState.Paused;
                    break;
                case GameState.Paused:
                    if (key == Keys.Escape || key == Keys.P) state = GameState.Playing;
                    else if (key == Keys.R) StartGame();
                    break;
                case GameState.GameOver:
                    if (key == Keys.Enter || key == Keys.Space || key == Keys.R) StartGame();
                    else if (key == Keys.Escape) state = GameState.Menu;
                    break;
            }
        }

        protected override void OnDeactivate(EventArgs e)
        {
            if (state == GameState.Playing) state = GameState.Paused;
            base.OnDeactivate(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            float time = (float)clock.Elapsed.TotalSeconds;
            using (var pg = Graphics.FromImage(pixel))
            {
                renderer.DrawWorld(pg, world, state, time);
            }

            var g = e.Graphics;
            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.DrawImage(pixel, new Rectangle(0, 0, WinW, WinH));
            renderer.DrawOverlay(g, world, state, time);
        }

        private void SaveShot()
        {
            float time = (float)clock.Elapsed.TotalSeconds;
            using var bmp = new Bitmap(WinW, WinH);
            using (var g = Graphics.FromImage(bmp))
            {
                using (var pg = Graphics.FromImage(pixel))
                {
                    renderer.DrawWorld(pg, world, state, time);
                }
                g.InterpolationMode = InterpolationMode.NearestNeighbor;
                g.PixelOffsetMode = PixelOffsetMode.Half;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.DrawImage(pixel, new Rectangle(0, 0, WinW, WinH));
                renderer.DrawOverlay(g, world, state, time);
            }

            string dir = Path.Combine(AppContext.BaseDirectory, "shots");
            Directory.CreateDirectory(dir);
            string file = Path.Combine(dir, $"nightwatch_{DateTime.Now:yyyyMMdd_HHmmss}.png");
            bmp.Save(file, ImageFormat.Png);
        }
    }
}
