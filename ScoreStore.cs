using System.Text.Json;

namespace NightWatch
{
    /// <summary>最高分的读写：存成程序目录下的 save.json，读写失败时静默忽略。</summary>
    internal static class ScoreStore
    {
        private static readonly string SavePath = Path.Combine(AppContext.BaseDirectory, "save.json");

        public static int LoadBest()
        {
            try
            {
                if (!File.Exists(SavePath)) return 0;
                var data = JsonSerializer.Deserialize<SaveData>(File.ReadAllText(SavePath));
                return data?.Best ?? 0;
            }
            catch
            {
                return 0;
            }
        }

        public static void SaveBest(int best)
        {
            try
            {
                File.WriteAllText(SavePath, JsonSerializer.Serialize(new SaveData { Best = best }));
            }
            catch
            {
                // 程序目录不可写时不打断游戏
            }
        }

        private sealed class SaveData
        {
            public int Best { get; set; }
        }
    }
}
