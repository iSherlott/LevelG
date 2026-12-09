using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace LevelG.Game.World
{
    public class ChunkManager
    {
        private readonly ConcurrentDictionary<(int, int), Chunk> chunks = new();

        private readonly int worldHeight;
        private readonly int seed;

        public ChunkManager(int worldHeight, int seed)
        {
            this.worldHeight = worldHeight;
            this.seed = seed;
        }

        public Chunk GetOrCreateChunk(int cx, int cy)
        {
            return chunks.GetOrAdd((cx, cy), key =>
            {
                var chunk = new Chunk(cx, cy);

                if (!ChunkPersistenceService.TryLoadChunk(chunk))
                {
                    WorldChunkGenerator.GenerateChunk(chunk, worldHeight, seed);
                }

                return chunk;
            });
        }

        public IEnumerable<KeyValuePair<(int, int), Chunk>> GetLoadedChunks()
            => chunks.ToArray(); // snapshot seguro

        public void UnloadChunksOutside(HashSet<(int, int)> keep)
        {
            foreach (var kv in chunks.ToArray())
            {
                if (!keep.Contains(kv.Key))
                {
                    ChunkPersistenceService.SaveChunk(kv.Value);
                    chunks.TryRemove(kv.Key, out _);
                }
            }
        }
    }
}
