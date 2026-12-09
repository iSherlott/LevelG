namespace LevelG.Game.World
{
    public class Chunk
    {
        public const int Size = 32;

        public int ChunkX { get; }
        public int ChunkY { get; }

        public TileType[,] Tiles { get; set; } = new TileType[Size, Size];

        public bool IsDirty { get; set; }
        public BiomeType Biome { get; set; }

        public Chunk(int cx, int cy)
        {
            ChunkX = cx;
            ChunkY = cy;
        }
    }
}
