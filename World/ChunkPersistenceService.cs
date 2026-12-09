using System.IO;
using System.Text.Json;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace LevelG.Game.World
{
    public static class ChunkPersistenceService
    {
        private static string PathFor(int cx, int cy)
            => $"world/chunk_{cx}_{cy}.json";

        public static bool TryLoadChunk(Chunk chunk)
        {
            var path = PathFor(chunk.ChunkX, chunk.ChunkY);
            if (!File.Exists(path)) return false;

            var data = File.ReadAllText(path);
            chunk.Tiles = JsonSerializer.Deserialize<TileType[,]>(data);
            return true;
        }

        public static void SaveChunk(Chunk chunk)
        {
            if (!chunk.IsDirty) return;

            Directory.CreateDirectory("world");

            var data = JsonSerializer.Serialize(chunk.Tiles);
            File.WriteAllText(PathFor(chunk.ChunkX, chunk.ChunkY), data);

            chunk.IsDirty = false;
        }
    }
}
