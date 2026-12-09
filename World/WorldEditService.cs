using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace LevelG.Game.World
{
    public class WorldEditService
    {
        private readonly ChunkManager chunkManager;

        public WorldEditService(ChunkManager manager)
        {
            chunkManager = manager;
        }

        public void SetTile(int tileX, int tileY, TileType type)
        {
            int cx = FloorDiv(tileX, Chunk.Size);
            int cy = FloorDiv(tileY, Chunk.Size);

            int lx = Mod(tileX, Chunk.Size);
            int ly = Mod(tileY, Chunk.Size);

            var chunk = chunkManager.GetOrCreateChunk(cx, cy);
            chunk.Tiles[ly, lx] = type;
            chunk.IsDirty = true;
        }

        private static int FloorDiv(int a, int b)
        {
            int r = a / b;
            if ((a ^ b) < 0 && a % b != 0) r--;
            return r;
        }

        private static int Mod(int a, int b)
        {
            int r = a % b;
            return r < 0 ? r + b : r;
        }
    }
}
