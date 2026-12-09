using System.Drawing;
using LevelG.Game;
using LevelG.Game.World;
using WorldChunk = LevelG.Game.World.Chunk;

namespace LevelG.UI
{
    public class MiniMap
    {
        private readonly ChunkManager manager;
        private readonly Player player;

        public int Width { get; } = 200;
        public int Height { get; } = 120;

        private const int RadiusX = 100;
        private const int RadiusY = 60;

        public MiniMap(ChunkManager manager, Player player)
        {
            this.manager = manager;
            this.player = player;
        }

        public void Draw(Graphics g, int screenWidth)
        {
            int x0 = screenWidth - Width - 10;
            int y0 = 10;

            g.FillRectangle(Brushes.Black, x0 - 2, y0 - 2, Width + 4, Height + 4);
            g.FillRectangle(Brushes.DarkSlateGray, x0, y0, Width, Height);

            int pxTile = (int)(player.Bounds.X / TileMap.TileSize);
            int pyTile = (int)(player.Bounds.Y / TileMap.TileSize);

            foreach (var kv in manager.GetLoadedChunks())
            {
                WorldChunk chunk = kv.Value;

                Brush brush = chunk.Biome switch
                {
                    BiomeType.Plains => Brushes.Green,
                    BiomeType.Forest => Brushes.DarkGreen,
                    BiomeType.Desert => Brushes.Goldenrod,
                    BiomeType.Snow => Brushes.LightBlue,
                    _ => Brushes.Magenta
                };

                int baseX = chunk.ChunkX * Chunk.Size;
                int baseY = chunk.ChunkY * Chunk.Size;

                for (int y = 0; y < Chunk.Size; y++)
                    for (int x = 0; x < Chunk.Size; x++)
                    {
                        if (chunk.Tiles[y, x] == TileType.Empty) continue;

                        int dx = baseX + x - pxTile;
                        int dy = baseY + y - pyTile;

                        if (dx < -RadiusX || dx >= RadiusX ||
                            dy < -RadiusY || dy >= RadiusY)
                            continue;

                        int px = x0 + Width / 2 + dx;
                        int py = y0 + Height / 2 + dy;

                        if (px < x0 || py < y0 || px >= x0 + Width || py >= y0 + Height)
                            continue;

                        g.FillRectangle(brush, px, py, 1, 1);
                    }
            }

            g.FillEllipse(
                Brushes.Red,
                x0 + Width / 2 - 2,
                y0 + Height / 2 - 2,
                4,
                4
            );

            g.DrawString(
                $"X: {pxTile}  Y: {pyTile}",
                SystemFonts.DefaultFont,
                Brushes.White,
                x0,
                y0 + Height + 6
            );
        }
    }
}
