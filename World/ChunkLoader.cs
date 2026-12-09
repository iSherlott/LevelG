using System;
using System.Threading;
using System.Threading.Tasks;

namespace LevelG.Game.World
{
    public class ChunkLoader
    {
        private readonly ChunkManager chunkManager;

        public ChunkLoader(ChunkManager manager)
        {
            chunkManager = manager;
        }

        public Task PreloadAsync(
            int centerChunkX,
            int centerChunkY,
            int radiusChunks,
            IProgress<float> progress,
            CancellationToken token)
        {
            return Task.Run(() =>
            {
                int total = (radiusChunks * 2 + 1) * (radiusChunks * 2 + 1);
                int loaded = 0;

                for (int y = -radiusChunks; y <= radiusChunks; y++)
                {
                    for (int x = -radiusChunks; x <= radiusChunks; x++)
                    {
                        token.ThrowIfCancellationRequested();

                        chunkManager.GetOrCreateChunk(
                            centerChunkX + x,
                            centerChunkY + y
                        );

                        loaded++;
                        progress.Report((float)loaded / total);
                    }
                }
            }, token);
        }
    }
}
