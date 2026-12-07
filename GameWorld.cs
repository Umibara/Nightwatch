using System.Drawing;

namespace NightWatch
{
    /// <summary>游戏世界：负责规则、物品生成、碰撞、计分和能量系统。</summary>
    internal sealed class GameWorld
    {
        public const float Width = 480f;
        public const float Height = 320f;

        public readonly Player Player = new();
        public readonly List<FallingItem> Items = new();
        public readonly List<Particle> Sparks = new();
        public readonly List<FloatingText> Texts = new();

        public float Score { get; private set; }
        public float Energy { get; private set; } = 100f;
        public float Elapsed { get; private set; }
        public int Level { get; private set; } = 1;
        public int Combo { get; private set; }
        public int Best { get; private set; }
        public bool NewRecord { get; private set; }
        public float Shake { get; private set; }
        public float HitFlash { get; private set; }

        /// <summary>连击倍率：每 4 连击加 0.15，最高 2.8 倍。</summary>
        public float Multiplier => 1f + MathF.Min(1.8f, 0.15f * (Combo / 4));

        private readonly Random rng = new();
        private float spawnTimer;

        public GameWorld()
        {
            Best = ScoreStore.LoadBest();
        }

        public void Reset()
        {
            Player.Reset();
            Items.Clear();
            Sparks.Clear();
            Texts.Clear();
            Score = 0f;
            Energy = 100f;
            Elapsed = 0f;
            Level = 1;
            Combo = 0;
            NewRecord = false;
            Shake = 0f;
            HitFlash = 0f;
            spawnTimer = 0.7f;
        }

        public void Update(float dt, bool left, bool right)
        {
            Elapsed += dt;
            Player.Update(dt, left, right);
            Shake = MathF.Max(0f, Shake - dt);
            HitFlash = MathF.Max(0f, HitFlash - dt * 2.2f);

            Energy = MathF.Max(0f, Energy - (3.0f + 0.25f * (Level - 1)) * dt);
            Level = Math.Min(9, 1 + (int)(Score / 200f));

            spawnTimer -= dt;
            if (spawnTimer <= 0f)
            {
                SpawnItem();
                float interval = MathF.Max(0.32f, 0.78f - 0.04f * (Level - 1));
                spawnTimer = interval * (0.85f + 0.30f * (float)rng.NextDouble());
            }

            for (int i = Items.Count - 1; i >= 0; i--)
            {
                var item = Items[i];
                item.Update(dt);
                if (item.Bounds.IntersectsWith(Player.Bounds))
                {
                    if (item.Kind == ItemKind.Coffee) CollectCoffee(item);
                    else CollectDrowsy(item);
                    Items.RemoveAt(i);
                }
                else if (item.Y > Height + 16f)
                {
                    Items.RemoveAt(i);
                }
            }

            UpdateSparks(dt);
            UpdateTexts(dt);
        }

        private void SpawnItem()
        {
            float drowsyChance = MathF.Min(0.55f, 0.32f + 0.03f * (Level - 1));
            bool drowsy = rng.NextDouble() < drowsyChance;
            float x = 18f + (float)rng.NextDouble() * (Width - 36f);
            float speed = (80f + 15f * (Level - 1)) * (0.90f + 0.20f * (float)rng.NextDouble());
            Items.Add(new FallingItem(drowsy ? ItemKind.Drowsy : ItemKind.Coffee, x, speed));
        }

        private void CollectCoffee(FallingItem item)
        {
            float gain = 10f * Multiplier;
            Score += gain;
            Combo++;
            Energy = MathF.Min(100f, Energy + 9f);
            Burst(item.X, item.Y, Palette.Coffee, 10);
            AddText(item.X, item.Y - 6f, "+" + MathF.Round(gain), Palette.Gold);
        }

        private void CollectDrowsy(FallingItem item)
        {
            Score = MathF.Max(0f, Score - 6f);
            Combo = 0;
            Energy = MathF.Max(0f, Energy - 18f);
            Shake = 0.35f;
            HitFlash = 1f;
            Burst(item.X, item.Y, Palette.Drowsy, 12);
            AddText(item.X, item.Y - 6f, "-18 能量", Palette.Danger);
        }

        private void Burst(float x, float y, Color color, int count)
        {
            for (int i = 0; i < count; i++)
            {
                float angle = (float)(rng.NextDouble() * Math.PI * 2);
                float speed = 20f + (float)rng.NextDouble() * 70f;
                float life = 0.30f + (float)rng.NextDouble() * 0.35f;
                Sparks.Add(new Particle
                {
                    X = x,
                    Y = y,
                    Vx = MathF.Cos(angle) * speed,
                    Vy = MathF.Sin(angle) * speed - 30f,
                    Life = life,
                    MaxLife = life,
                    Size = rng.Next(0, 10) < 4 ? 2f : 1f,
                    Color = color
                });
            }
        }

        private void AddText(float x, float y, string text, Color color)
        {
            Texts.Add(new FloatingText
            {
                X = x,
                Y = y,
                Text = text,
                Color = color,
                Life = 0.9f,
                MaxLife = 0.9f
            });
        }

        private void UpdateSparks(float dt)
        {
            for (int i = Sparks.Count - 1; i >= 0; i--)
            {
                var p = Sparks[i];
                p.Life -= dt;
                if (p.Life <= 0f)
                {
                    Sparks.RemoveAt(i);
                    continue;
                }
                p.Vy += 260f * dt;
                p.X += p.Vx * dt;
                p.Y += p.Vy * dt;
                Sparks[i] = p;
            }
        }

        private void UpdateTexts(float dt)
        {
            for (int i = Texts.Count - 1; i >= 0; i--)
            {
                var t = Texts[i];
                t.Life -= dt;
                if (t.Life <= 0f)
                {
                    Texts.RemoveAt(i);
                    continue;
                }
                t.Y -= 22f * dt;
                Texts[i] = t;
            }
        }

        /// <summary>本局结束：刷新并持久化最高分。</summary>
        public void Finish()
        {
            int score = (int)MathF.Round(Score);
            if (score > Best)
            {
                Best = score;
                NewRecord = true;
                ScoreStore.SaveBest(score);
            }
        }
    }
}
