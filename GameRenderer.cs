using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace NightWatch
{
    /// <summary>渲染器：像素场景、HUD、菜单、暂停和结算界面。</summary>
    internal sealed class GameRenderer
    {
        private const int PixelW = 480;
        private const int PixelH = 320;
        private const int WinW = 960;
        private const int WinH = 640;

        private static readonly Font TitleFont = new("Microsoft YaHei", 76, FontStyle.Bold, GraphicsUnit.Pixel);
        private static readonly Font SubFont = new("Consolas", 22, FontStyle.Bold, GraphicsUnit.Pixel);
        private static readonly Font BodyFont = new("Microsoft YaHei", 20, FontStyle.Regular, GraphicsUnit.Pixel);
        private static readonly Font SmallFont = new("Microsoft YaHei", 15, FontStyle.Regular, GraphicsUnit.Pixel);
        private static readonly Font HudLabelFont = new("Consolas", 13, FontStyle.Bold, GraphicsUnit.Pixel);
        private static readonly Font HudValueFont = new("Consolas", 26, FontStyle.Bold, GraphicsUnit.Pixel);
        private static readonly Font PanelTitleFont = new("Microsoft YaHei", 38, FontStyle.Bold, GraphicsUnit.Pixel);
        private static readonly Font HintFont = new("Microsoft YaHei", 18, FontStyle.Regular, GraphicsUnit.Pixel);
        private static readonly Font FloatFont = new("Microsoft YaHei", 20, FontStyle.Bold, GraphicsUnit.Pixel);

        private Bitmap background;
        private readonly Random bgRandom = new(20261204);

        private static readonly string[] PlayerRows =
        {
            "................",
            "................",
            ".....HHHHHH.....",
            "....HHHHHHHH....",
            "....HSSSSSSH....",
            "....HSESEESH....",
            "....HSSSSSSH....",
            ".....HSSSSH.....",
            "....BBBBBBBB....",
            "...BBBBBBBBBB...",
            "...BBSBBBBSBB...",
            "...BBBBBBBBBB...",
            "....BBBBBBBB....",
            "....BBBBBBBB....",
            "....BB....BB....",
            "....BB....BB....",
            "....DD....DD....",
            "................",
            "................",
            "................"
        };

        private static readonly Dictionary<char, Color> PlayerMap = new()
        {
            ['H'] = Palette.PlayerHood,
            ['S'] = Palette.PlayerSkin,
            ['E'] = Palette.PlayerEye,
            ['B'] = Palette.PlayerBody,
            ['D'] = Palette.PlayerDark
        };

        private static readonly string[] CupRows =
        {
            "....S.....",
            "...S......",
            "..CCCCCC..",
            "..CEEEEC..",
            "..CEEEEC..",
            "..CCCCC...",
            "...CCCC...",
            "...CCCC...",
            "....CC....",
            "..........",
            "..........",
            ".........."
        };

        private static readonly Dictionary<char, Color> CupMap = new()
        {
            ['C'] = Palette.Cup,
            ['E'] = Palette.CoffeeDark,
            ['S'] = Color.FromArgb(160, 240, 245, 255)
        };

        private static readonly string[] CloudRows =
        {
            "....ZZZZ....",
            "..ZZZZZZZZ..",
            ".ZZZZZZZZZZ.",
            "ZZZZZZZZZZZZ",
            "ZZEEZZZZEEZZ",
            "ZZZZZZZZZZZZ",
            "ZZZZZZZZZZZZ",
            ".ZZZZZZZZZZ.",
            "..ZZZZZZZZ..",
            "............"
        };

        private static readonly Dictionary<char, Color> CloudMap = new()
        {
            ['Z'] = Palette.Drowsy,
            ['E'] = Palette.DrowsyEye
        };

        public void DrawWorld(Graphics g, GameWorld w, GameState state, float time)
        {
            g.SmoothingMode = SmoothingMode.None;
            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode = PixelOffsetMode.Half;

            EnsureBackground();

            float shakeX = 0f;
            float shakeY = 0f;
            if (w.Shake > 0.001f)
            {
                float k = w.Shake / 0.35f;
                shakeX = MathF.Sin(time * 110f) * 3f * k;
                shakeY = MathF.Cos(time * 90f) * 2f * k;
            }

            var saved = g.Save();
            g.TranslateTransform(shakeX, shakeY);

            g.DrawImageUnscaled(background, 0, 0);

            foreach (var item in w.Items) DrawItem(g, item, time);
            DrawPlayer(g, w.Player, time);
            foreach (var p in w.Sparks) DrawParticle(g, p);

            g.Restore(saved);

            if (w.HitFlash > 0.01f)
            {
                PixelArt.Rect(g, 0, 0, PixelW, PixelH,
                    Color.FromArgb((int)(80 * w.HitFlash), 255, 70, 90));
            }
        }

        private void EnsureBackground()
        {
            if (background != null) return;

            background = new Bitmap(PixelW, PixelH);
            using var g = Graphics.FromImage(background);
            g.SmoothingMode = SmoothingMode.None;

            using (var sky = new LinearGradientBrush(
                       new Rectangle(0, 0, PixelW, PixelH),
                       Palette.SkyTop, Palette.SkyLow, 90f))
            {
                sky.InterpolationColors = new ColorBlend(3)
                {
                    Colors = new[] { Palette.SkyTop, Palette.SkyMid, Palette.SkyLow },
                    Positions = new[] { 0f, 0.55f, 1f }
                };
                g.FillRectangle(sky, 0, 0, PixelW, PixelH);
            }

            for (int i = 0; i < 72; i++)
            {
                int x = bgRandom.Next(0, PixelW);
                int y = bgRandom.Next(0, 214);
                int size = bgRandom.Next(0, 10) < 2 ? 2 : 1;
                Color c = bgRandom.Next(0, 3) == 0 ? Palette.StarDim : Palette.Star;
                PixelArt.Rect(g, x, y, size, size, c);
            }

            g.FillEllipse(PixelArt.Brush(Palette.Moon), 386, 50, 34, 34);
            g.FillEllipse(PixelArt.Brush(Palette.MoonShade), 396, 60, 7, 7);
            g.FillEllipse(PixelArt.Brush(Palette.MoonShade), 407, 71, 5, 5);
            g.FillEllipse(PixelArt.Brush(Palette.MoonShade), 392, 74, 4, 4);

            int farX = -10;
            while (farX < PixelW + 10)
            {
                int bw = bgRandom.Next(34, 62);
                int bh = bgRandom.Next(36, 78);
                PixelArt.Rect(g, farX, 296 - bh, bw, bh, Palette.BuildingFar);
                for (int wy = 296 - bh + 6; wy < 288; wy += 9)
                {
                    for (int wx = farX + 5; wx < farX + bw - 5; wx += 8)
                    {
                        if (bgRandom.Next(0, 100) < 16)
                        {
                            PixelArt.Rect(g, wx, wy, 2, 3, Color.FromArgb(120, Palette.Window));
                        }
                    }
                }
                farX += bw + bgRandom.Next(2, 6);
            }

            int nearX = -20;
            while (nearX < PixelW + 20)
            {
                int bw = bgRandom.Next(40, 76);
                int bh = bgRandom.Next(26, 58);
                PixelArt.Rect(g, nearX, 296 - bh, bw, bh, Palette.Building);
                nearX += bw + bgRandom.Next(4, 12);
            }

            using (var glowPath = new GraphicsPath())
            {
                glowPath.AddEllipse(210, 148, 62, 62);
                using var glow = new PathGradientBrush(glowPath)
                {
                    CenterColor = Color.FromArgb(64, 255, 214, 128),
                    SurroundColors = new[] { Color.FromArgb(0, 255, 214, 128) }
                };
                g.FillPath(glow, glowPath);
            }

            PixelArt.Rect(g, 238, 190, 4, 108, Palette.Building);
            PixelArt.Rect(g, 232, 184, 16, 5, Palette.Building);
            PixelArt.Rect(g, 236, 188, 8, 2, Palette.Lamp);

            using (var cone = new GraphicsPath())
            {
                cone.AddPolygon(new[]
                {
                    new PointF(234, 190), new PointF(246, 190),
                    new PointF(302, 302), new PointF(178, 302)
                });
                g.FillPath(PixelArt.Brush(Color.FromArgb(24, 255, 214, 128)), cone);
            }

            PixelArt.Rect(g, 0, 296, PixelW, 24, Palette.Road);
            PixelArt.Rect(g, 0, 296, PixelW, 2, Color.FromArgb(40, 70, 80, 120));
            for (int x = 0; x < PixelW; x += 40)
            {
                PixelArt.Rect(g, x, 312, 18, 2, Color.FromArgb(38, 90, 100, 140));
            }
        }

        private static void DrawPlayer(Graphics g, Player player, float time)
        {
            int x = (int)MathF.Round(player.X) - 8;
            int baseY = (int)Player.FloorY - 20;

            int bob;
            if (MathF.Abs(player.Vx) > 20f)
            {
                bob = (int)MathF.Round(MathF.Sin(player.WalkPhase) * 1.2f);
            }
            else
            {
                bob = (int)MathF.Round(MathF.Sin(time * 2.2f) * 0.8f);
            }

            g.FillEllipse(PixelArt.Brush(Color.FromArgb(110, 0, 0, 0)),
                player.X - 9f, Player.FloorY - 2f, 18f, 5f);

            PixelArt.Sprite(g, PlayerRows, x, baseY + bob, PlayerMap, player.Facing < 0);
        }

        private static void DrawItem(Graphics g, FallingItem item, float time)
        {
            int x = (int)MathF.Round(item.X);
            int y = (int)MathF.Round(item.Y);

            if (item.Kind == ItemKind.Coffee)
            {
                PixelArt.Sprite(g, CupRows, x - 5, y - 6, CupMap);
                int sx = x + (int)(MathF.Sin(item.Phase) * 1.5f);
                PixelArt.Rect(g, sx, y - 9, 1, 1, Color.FromArgb(150, 235, 240, 255));
                PixelArt.Rect(g, sx + 2, y - 11, 1, 1, Color.FromArgb(90, 235, 240, 255));
            }
            else
            {
                int bob = (int)(MathF.Sin(item.Phase * 0.8f) * 1.2f);
                PixelArt.Sprite(g, CloudRows, x - 6, y - 5 + bob, CloudMap);
                DrawZ(g, x + 8, y - 10 + (int)MathF.Sin(item.Phase), Palette.Drowsy);
            }
        }

        private static void DrawZ(Graphics g, int x, int y, Color c)
        {
            PixelArt.Rect(g, x, y, 3, 1, c);
            PixelArt.Rect(g, x + 1, y + 1, 1, 1, c);
            PixelArt.Rect(g, x, y + 2, 3, 1, c);
        }

        private static void DrawParticle(Graphics g, Particle p)
        {
            float a = Math.Clamp(p.Life / p.MaxLife, 0f, 1f);
            var c = Color.FromArgb((int)(220 * a), p.Color);
            g.FillRectangle(PixelArt.Brush(c), p.X, p.Y, p.Size, p.Size);
        }

        public void DrawOverlay(Graphics g, GameWorld w, GameState state, float time)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            if (state == GameState.Menu)
            {
                DrawMenu(g, w.Best, time);
            }
            else
            {
                DrawHud(g, w);
                if (state == GameState.Paused) DrawPause(g);
                if (state == GameState.GameOver) DrawGameOver(g, w);
            }

            DrawFloatingTexts(g, w);
        }

        private static void DrawHud(Graphics g, GameWorld w)
        {
            using (var shade = new LinearGradientBrush(
                       new Rectangle(0, 0, WinW, 112),
                       Color.FromArgb(170, 5, 7, 18), Color.FromArgb(0, 5, 7, 18), 90f))
            {
                g.FillRectangle(shade, 0, 0, WinW, 112);
            }

            PixelArt.TextLeft(g, "SCORE", HudLabelFont, Palette.TextDim, 30, 16);
            PixelArt.TextLeft(g, ((int)w.Score).ToString("0000"), HudValueFont, Palette.Text, 30, 32);

            PixelArt.Text(g, "LEVEL", HudLabelFont, Palette.TextDim,
                new RectangleF(WinW - 250, 16, 220, 20), StringAlignment.Far);
            PixelArt.Text(g, w.Level.ToString("00"), HudValueFont, Palette.Text,
                new RectangleF(WinW - 250, 32, 220, 34), StringAlignment.Far);

            if (w.Combo > 1)
            {
                PixelArt.Text(g, $"COMBO  {w.Combo}    x{w.Multiplier:0.00}", HudLabelFont,
                    Palette.Gold, new RectangleF(0, 18, WinW, 20));
            }

            const float barW = 360f;
            const float barH = 14f;
            float barX = (WinW - barW) / 2f;
            float barY = WinH - 40f;

            PixelArt.RoundRect(g, new RectangleF(barX, barY, barW, barH), 7f,
                Color.FromArgb(200, 12, 14, 28), Palette.PanelLine, 1.5f);

            float pct = Math.Clamp(w.Energy / 100f, 0f, 1f);
            Color fill = pct > 0.55f ? Palette.Energy
                       : pct > 0.25f ? Palette.EnergyMid
                       : Palette.EnergyLow;
            float fillW = (barW - 4f) * pct;
            if (fillW > 16f)
            {
                PixelArt.RoundRect(g, new RectangleF(barX + 2f, barY + 2f, fillW, barH - 4f),
                    5f, fill, Color.Transparent, 0f);
            }
            else if (fillW > 2f)
            {
                PixelArt.Rect(g, barX + 2f, barY + 2f, fillW, barH - 4f, fill);
            }

            PixelArt.Text(g, "ENERGY", HudLabelFont, Palette.TextDim,
                new RectangleF(barX - 90f, barY - 2f, 80f, 18f), StringAlignment.Far);
            PixelArt.Text(g, $"{(int)w.Energy}%", HudLabelFont, Palette.Text,
                new RectangleF(barX + barW + 10f, barY - 2f, 70f, 18f), StringAlignment.Near);
        }

        private static void DrawMenu(Graphics g, int best, float time)
        {
            g.FillRectangle(PixelArt.Brush(Color.FromArgb(120, 4, 5, 14)), 0, 0, WinW, WinH);

            PixelArt.Text(g, "守夜人", TitleFont, Color.FromArgb(70, 0, 0, 0),
                new RectangleF(4, 100, WinW, 96));
            PixelArt.Text(g, "守夜人", TitleFont, Palette.Text,
                new RectangleF(0, 96, WinW, 96));

            PixelArt.Text(g, "T H E   L A S T   C O F F E E", SubFont, Palette.Gold,
                new RectangleF(0, 196, WinW, 30));

            PixelArt.Text(g, "凌晨三点，deadline 还在前面。", BodyFont, Palette.Text,
                new RectangleF(0, 276, WinW, 28));
            PixelArt.Text(g, "接住落下的咖啡补充能量，躲开紫色困意。", BodyFont, Palette.TextDim,
                new RectangleF(0, 306, WinW, 28));
            PixelArt.Text(g, "能量耗尽，你就睡着了。", BodyFont, Palette.TextDim,
                new RectangleF(0, 336, WinW, 28));

            PixelArt.Text(g, "A / D 或 方向键  移动", HintFont, Palette.TextDim,
                new RectangleF(0, 396, WinW, 26));

            int alpha = (int)(150 + 105 * MathF.Sin(time * 3.2f));
            PixelArt.Text(g, "按 Enter 开始", HintFont, Color.FromArgb(alpha, Palette.Text),
                new RectangleF(0, 452, WinW, 30));

            PixelArt.Text(g, $"HIGH SCORE   {best:0000}", HudLabelFont, Palette.TextDim,
                new RectangleF(0, 520, WinW, 20));

            PixelArt.Text(g, "F12 保存截图　·　Esc 暂停", SmallFont,
                Color.FromArgb(160, Palette.TextDim), new RectangleF(0, 596, WinW, 20));
        }

        private static void DrawPause(Graphics g)
        {
            g.FillRectangle(PixelArt.Brush(Color.FromArgb(150, 3, 4, 12)), 0, 0, WinW, WinH);
            PixelArt.Text(g, "已暂停", PanelTitleFont, Palette.Text,
                new RectangleF(0, 258, WinW, 50));
            PixelArt.Text(g, "Esc / P 继续　　R 重新开始", HintFont, Palette.TextDim,
                new RectangleF(0, 330, WinW, 26));
        }

        private static void DrawGameOver(Graphics g, GameWorld w)
        {
            g.FillRectangle(PixelArt.Brush(Color.FromArgb(170, 3, 4, 12)), 0, 0, WinW, WinH);

            var panel = new RectangleF(220, 118, 520, 424);
            PixelArt.RoundRect(g, panel, 18f, Palette.Panel, Palette.PanelLine, 1.5f);

            PixelArt.Text(g, "睡着了……", PanelTitleFont, Palette.Text,
                new RectangleF(panel.X, 150, panel.Width, 50));

            if (w.NewRecord)
            {
                PixelArt.Text(g, "NEW RECORD", SubFont, Palette.Gold,
                    new RectangleF(panel.X, 204, panel.Width, 26));
            }

            DrawStat(g, panel, 256, "本局得分", ((int)w.Score).ToString());
            DrawStat(g, panel, 296, "最高纪录", w.Best.ToString());
            DrawStat(g, panel, 336, "到达等级", "LV." + w.Level);
            DrawStat(g, panel, 376, "坚持时长", FormatTime(w.Elapsed));

            PixelArt.Text(g, Grade(w.Score), BodyFont, Palette.Gold,
                new RectangleF(panel.X, 424, panel.Width, 28));
            PixelArt.Text(g, "Enter 再来一局　　Esc 回主菜单", HintFont, Palette.TextDim,
                new RectangleF(panel.X, 480, panel.Width, 26));
        }

        private static void DrawStat(Graphics g, RectangleF panel, float y, string label, string value)
        {
            PixelArt.Text(g, label, BodyFont, Palette.TextDim,
                new RectangleF(panel.X + 56, y, 200, 28), StringAlignment.Near);
            PixelArt.Text(g, value, HudValueFont, Palette.Text,
                new RectangleF(panel.Right - 256, y - 3, 200, 34), StringAlignment.Far);
        }

        private static void DrawFloatingTexts(Graphics g, GameWorld w)
        {
            foreach (var t in w.Texts)
            {
                float a = Math.Clamp(t.Life / t.MaxLife, 0f, 1f);
                var c = Color.FromArgb((int)(255 * a), t.Color);
                var size = g.MeasureString(t.Text, FloatFont);
                PixelArt.TextLeft(g, t.Text, FloatFont, c,
                    t.X * 2f - size.Width / 2f, t.Y * 2f);
            }
        }

        private static string FormatTime(float seconds)
        {
            int s = (int)seconds;
            return $"{s / 60:00}:{s % 60:00}";
        }

        private static string Grade(float score) => score switch
        {
            >= 1500f => "传说级守夜人",
            >= 900f => "像样的一夜",
            >= 450f => "勉强撑住了",
            >= 150f => "眼皮在打架",
            _ => "刚坐下就睡着了"
        };
    }
}
