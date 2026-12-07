using System.Drawing;
using System.Drawing.Drawing2D;

namespace NightWatch
{
    /// <summary>像素绘制工具：统一管理画刷缓存、点阵精灵和居中文字。</summary>
    internal static class PixelArt
    {
        private static readonly Dictionary<Color, SolidBrush> BrushCache = new();

        public static SolidBrush Brush(Color c)
        {
            if (!BrushCache.TryGetValue(c, out var b))
            {
                b = new SolidBrush(c);
                BrushCache[c] = b;
            }
            return b;
        }

        public static void Rect(Graphics g, float x, float y, float w, float h, Color c)
        {
            g.FillRectangle(Brush(c), x, y, w, h);
        }

        /// <summary>按字符点阵绘制精灵，'.' 和空格表示透明。</summary>
        public static void Sprite(Graphics g, string[] rows, int x, int y,
                                  Dictionary<char, Color> map, bool flip = false)
        {
            int width = rows[0].Length;
            for (int r = 0; r < rows.Length; r++)
            {
                string line = rows[r];
                for (int c = 0; c < line.Length; c++)
                {
                    char ch = line[c];
                    if (ch == '.' || ch == ' ') continue;
                    if (!map.TryGetValue(ch, out var col)) continue;
                    int px = flip ? x + width - 1 - c : x + c;
                    g.FillRectangle(Brush(col), px, y + r, 1, 1);
                }
            }
        }

        public static void Text(Graphics g, string text, Font font, Color color, RectangleF rect,
                                StringAlignment h = StringAlignment.Center,
                                StringAlignment v = StringAlignment.Center)
        {
            using var sf = new StringFormat { Alignment = h, LineAlignment = v };
            g.DrawString(text, font, Brush(color), rect, sf);
        }

        public static void TextLeft(Graphics g, string text, Font font, Color color, float x, float y)
        {
            g.DrawString(text, font, Brush(color), x, y);
        }

        public static void RoundRect(Graphics g, RectangleF r, float radius, Color fill, Color border, float borderWidth = 1.5f)
        {
            using var path = new GraphicsPath();
            float d = radius * 2;
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            g.FillPath(Brush(fill), path);
            if (borderWidth > 0)
            {
                using var pen = new Pen(border, borderWidth);
                g.DrawPath(pen, path);
            }
        }

        public static Color WithAlpha(Color c, int a) => Color.FromArgb(a, c.R, c.G, c.B);
    }
}
