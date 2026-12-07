using System.Drawing;

namespace NightWatch
{
    /// <summary>玩家：地面上的守夜人，左右移动，带加速度和摩擦。</summary>
    internal sealed class Player
    {
        public const float FloorY = 302f;
        public const float MinX = 12f;
        public const float MaxX = 468f;
        public const float MaxSpeed = 360f;

        public float X { get; private set; } = 240f;
        public float Vx { get; private set; }
        public int Facing { get; private set; } = 1;
        public float WalkPhase { get; private set; }

        public RectangleF Bounds => new(X - 8f, FloorY - 20f, 16f, 20f);

        public void Update(float dt, bool left, bool right)
        {
            float dir = (right ? 1f : 0f) - (left ? 1f : 0f);
            if (dir != 0f)
            {
                Vx += dir * 1800f * dt;
                Facing = dir > 0f ? 1 : -1;
            }
            else
            {
                float friction = 2600f * dt;
                if (MathF.Abs(Vx) <= friction) Vx = 0f;
                else Vx -= MathF.Sign(Vx) * friction;
            }

            Vx = Math.Clamp(Vx, -MaxSpeed, MaxSpeed);
            X = Math.Clamp(X + Vx * dt, MinX, MaxX);
            if (X <= MinX || X >= MaxX) Vx = 0f;
            WalkPhase += MathF.Abs(Vx) * dt * 0.05f;
        }

        public void Reset()
        {
            X = 240f;
            Vx = 0f;
            Facing = 1;
            WalkPhase = 0f;
        }
    }

    internal enum ItemKind
    {
        Coffee,
        Drowsy
    }

    /// <summary>从天而降的物品：咖啡补给 / 困意团。</summary>
    internal sealed class FallingItem
    {
        public ItemKind Kind { get; }
        public float X { get; }
        public float Y { get; private set; }
        public float Speed { get; }
        public float Phase { get; private set; }

        public FallingItem(ItemKind kind, float x, float speed)
        {
            Kind = kind;
            X = x;
            Speed = speed;
            Y = -12f;
        }

        public RectangleF Bounds => Kind == ItemKind.Coffee
            ? new RectangleF(X - 5f, Y - 6f, 10f, 12f)
            : new RectangleF(X - 6f, Y - 6f, 12f, 12f);

        public void Update(float dt)
        {
            Y += Speed * dt;
            Phase += dt * 3f;
        }
    }

    /// <summary>命中时炸开的小像素块。</summary>
    internal struct Particle
    {
        public float X, Y, Vx, Vy;
        public float Life, MaxLife;
        public float Size;
        public Color Color;
    }

    /// <summary>向上飘的得分文字。</summary>
    internal struct FloatingText
    {
        public float X, Y;
        public float Life, MaxLife;
        public string Text;
        public Color Color;
    }
}
