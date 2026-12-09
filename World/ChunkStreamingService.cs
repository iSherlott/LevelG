using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace LevelG.Game.World
{
    public class ChunkStreamingService
    {
        private readonly ChunkManager manager;

        public int LoadRadiusChunks { get; set; } = 8;
        public int UnloadRadiusChunks { get; set; } = 10;

        public ChunkStreamingService(ChunkManager manager)
        {
            this.manager = manager;
        }

        public Task UpdateAsync(int centerChunkX, int centerChunkY)
        {
            return Task.Run(() =>
            {
                var keep = new HashSet<(int, int)>();

                for (int y = -LoadRadiusChunks; y <= LoadRadiusChunks; y++)
                    for (int x = -LoadRadiusChunks; x <= LoadRadiusChunks; x++)
                    {
                        int cx = centerChunkX + x;
                        int cy = centerChunkY + y;

                        keep.Add((cx, cy));
                        manager.GetOrCreateChunk(cx, cy);
                    }

                // 🔴 UNLOAD
                manager.UnloadChunksOutside(keep);
            });
        }
    }
}
