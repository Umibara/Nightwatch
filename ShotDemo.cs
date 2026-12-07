using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace NightWatch
{
    /// <summary>
    /// 离屏截图模式：不创建窗口，直接用渲染管线把三种游戏状态画成 PNG。
    /// 由 Program.Main 以 --shot 参数调用。
    /// </summary>
    internal static class ShotDemo
    {
        public static int Run(string outputDirectory)
        {
            Directory.CreateDirectory(outputDirectory);

            var renderer = new GameRenderer();
            var world = new GameWorld();
            using var pixel = new Bitmap(480, 320);

            Render(renderer, world, GameState.Menu, 6.4f, pixel,
                Path.Combine(outputDirectory, "01_menu.png"));

            world.Reset();
            var ai = new DemoAi();
            const float step = 1f / 120f;
            float time = 0f;
            bool playingShot = false;

            // 先玩一会儿，等到有连击、画面状态健康时截“游戏中”
            while (time < 90f && world.Energy > 0f)
            {
                ai.Update(world, step);
                world.Update(step, ai.Left, ai.Right);
                time += step;

                bool healthy = world.HitFlash <= 0.01f && world.Energy >= 40f;

                if (!playingShot && time >= 24f && world.Combo >= 3 && healthy)
                {
                    playingShot = true;
                    Render(renderer, world, GameState.Playing, time, pixel,
                        Path.Combine(outputDirectory, "02_playing.png"));
                }

                if (!playingShot && time >= 42f && world.Energy >= 25f && world.HitFlash <= 0.01f)
                {
                    playingShot = true;
                    Render(renderer, world, GameState.Playing, time, pixel,
                        Path.Combine(outputDirectory, "02_playing.png"));
                }

                if (playingShot) break;
            }

            if (!playingShot)
            {
                Render(renderer, world, GameState.Playing, time, pixel,
                    Path.Combine(outputDirectory, "02_playing.png"));
            }

            // 继续玩到能量耗尽；如果太能撑，150 秒后就不操作了，等困意自然把能量耗光
            int guard = 0;
            while (world.Energy > 0f && time < 300f && guard++ < 120 * 400)
            {
                bool giveUp = time > 150f;
                if (!giveUp) ai.Update(world, step);
                world.Update(step, !giveUp && ai.Left, !giveUp && ai.Right);
                time += step;
            }

            if (world.Energy > 0f)
            {
                Console.Error.WriteLine($"demo 模拟没有自然结束，score={world.Score} time={time:F1}");
                return 2;
            }

            world.Finish();
            Render(renderer, world, GameState.GameOver, time, pixel,
                Path.Combine(outputDirectory, "03_gameover.png"));

            Console.WriteLine($"shots -> {outputDirectory}  score={world.Score}  time={time:F1}s");
            return 0;
        }

        private static void Render(GameRenderer renderer, GameWorld world, GameState state,
            float time, Bitmap pixel, string file)
        {
            using var frame = new Bitmap(960, 640);
            using (var graphics = Graphics.FromImage(frame))
            {
                using (var worldGraphics = Graphics.FromImage(pixel))
                {
                    worldGraphics.Clear(Palette.SkyTop);
                    renderer.DrawWorld(worldGraphics, world, state, time);
                }

                graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
                graphics.PixelOffsetMode = PixelOffsetMode.Half;
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.DrawImage(pixel, new Rectangle(0, 0, 960, 640));
                renderer.DrawOverlay(graphics, world, state, time);
            }

            frame.Save(file, ImageFormat.Png);
        }

        /// <summary>会躲困意、会追咖啡的演示 AI。</summary>
        private sealed class DemoAi
        {
            private float timer;

            public bool Left { get; private set; }
            public bool Right { get; private set; }

            public void Update(GameWorld world, float dt)
            {
                timer -= dt;
                if (timer > 0f) return;
                timer = 0.14f;

                Left = false;
                Right = false;

                float px = world.Player.X;

                // 1) 困意快砸到头上了，先短距离躲一下
                float dangerX = px;
                float dangerDistance = 46f;
                bool foundDanger = false;

                foreach (var item in world.Items)
                {
                    if (item.Kind != ItemKind.Drowsy || item.Y < 236f) continue;
                    float distance = MathF.Abs(item.X - px);
                    if (distance < dangerDistance)
                    {
                        dangerDistance = distance;
                        dangerX = item.X;
                        foundDanger = true;
                    }
                }

                if (foundDanger)
                {
                    if (dangerX > px + 1f) Left = true;
                    else if (dangerX < px - 1f) Right = true;
                    else Left = px > 240f;
                    return;
                }

                // 2) 追最早落地的咖啡
                float targetX = px;
                float earliestY = -100f;

                foreach (var item in world.Items)
                {
                    if (item.Kind != ItemKind.Coffee || item.Y > 300f) continue;
                    if (item.Y > earliestY)
                    {
                        earliestY = item.Y;
                        targetX = item.X;
                    }
                }

                Left = targetX < px - 6f;
                Right = targetX > px + 6f;
            }
        }
    }
}
