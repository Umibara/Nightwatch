using System.Drawing;

namespace NightWatch
{
    /// <summary>全游戏的配色表，集中管理避免各处硬编码颜色。</summary>
    internal static class Palette
    {
        public static readonly Color SkyTop = Color.FromArgb(8, 10, 26);
        public static readonly Color SkyMid = Color.FromArgb(23, 27, 58);
        public static readonly Color SkyLow = Color.FromArgb(52, 37, 66);
        public static readonly Color Star = Color.FromArgb(232, 236, 255);
        public static readonly Color StarDim = Color.FromArgb(130, 138, 182);
        public static readonly Color Moon = Color.FromArgb(248, 238, 199);
        public static readonly Color MoonShade = Color.FromArgb(222, 206, 158);
        public static readonly Color Building = Color.FromArgb(15, 17, 33);
        public static readonly Color BuildingFar = Color.FromArgb(22, 25, 46);
        public static readonly Color Window = Color.FromArgb(240, 196, 90);
        public static readonly Color Ground = Color.FromArgb(12, 13, 26);
        public static readonly Color Road = Color.FromArgb(26, 28, 46);
        public static readonly Color Lamp = Color.FromArgb(255, 214, 128);
        public static readonly Color LampGlow = Color.FromArgb(70, 56, 26);
        public static readonly Color PlayerHood = Color.FromArgb(46, 50, 82);
        public static readonly Color PlayerSkin = Color.FromArgb(233, 196, 158);
        public static readonly Color PlayerBody = Color.FromArgb(58, 66, 104);
        public static readonly Color PlayerDark = Color.FromArgb(28, 31, 52);
        public static readonly Color PlayerEye = Color.FromArgb(30, 26, 40);
        public static readonly Color Coffee = Color.FromArgb(232, 190, 120);
        public static readonly Color CoffeeDark = Color.FromArgb(150, 104, 62);
        public static readonly Color Cup = Color.FromArgb(242, 242, 234);
        public static readonly Color Drowsy = Color.FromArgb(146, 118, 196);
        public static readonly Color DrowsyDark = Color.FromArgb(96, 76, 142);
        public static readonly Color DrowsyEye = Color.FromArgb(52, 38, 78);
        public static readonly Color Energy = Color.FromArgb(120, 226, 168);
        public static readonly Color EnergyMid = Color.FromArgb(250, 206, 96);
        public static readonly Color EnergyLow = Color.FromArgb(240, 96, 108);
        public static readonly Color Text = Color.FromArgb(238, 240, 252);
        public static readonly Color TextDim = Color.FromArgb(150, 156, 186);
        public static readonly Color Gold = Color.FromArgb(255, 208, 96);
        public static readonly Color Danger = Color.FromArgb(235, 96, 116);
        public static readonly Color Panel = Color.FromArgb(232, 14, 16, 32);
        public static readonly Color PanelLine = Color.FromArgb(90, 110, 130, 180);
    }
}
