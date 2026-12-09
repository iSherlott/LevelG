using System;
using System.Drawing;
using LevelG.Core.Camera;

namespace LevelG.Game.World
{
    public class TileMap
    {
        public const int TileSize = 32;

        private readonly ChunkManager chunkManager;

        // Exposto para loader / streaming
        public ChunkManager ChunkManager => chunkManager;

        public TileMap(int worldHeight, int seed)
        {
            chunkManager = new ChunkManager(worldHeight, seed);
        }

        // =====================================================
        // COLLISION (SAFE PARA CHUNKS INFINITOS)
        // =====================================================
        public bool Collides(RectangleF rect)
        {
            int left = (int)Math.Floor(rect.Left / TileSize);
            int right = (int)Math.Floor((rect.Right - 1) / TileSize);
            int top = (int)Math.Floor(rect.Top / TileSize);
            int bottom = (int)Math.Floor((rect.Bottom - 1) / TileSize);

            for (int y = top; y <= bottom; y++)
            {
                for (int x = left; x <= right; x++)
                {
                    int cx = FloorDiv(x, Chunk.Size);
                    int cy = FloorDiv(y, Chunk.Size);

                    int lx = Mod(x, Chunk.Size);
                    int ly = Mod(y, Chunk.Size);

                    var chunk = chunkManager.GetOrCreateChunk(cx, cy);

                    if (TileDefinition.IsSolid(chunk.Tiles[ly, lx]))
                        return true;
                }
            }

            return false;
        }

        // =====================================================
        // DRAW (CULLING TOTAL + GDI SAFE)
        // =====================================================
        public void Draw(Graphics g, Camera2D camera, int extraChunks)
        {
            // 🔴 proteção absoluta
            if (camera == null || camera.Zoom <= 0)
                return;

            float viewW = camera.ViewportSize.Width / camera.Zoom;
            float viewH = camera.ViewportSize.Height / camera.Zoom;

            if (float.IsNaN(viewW) || float.IsInfinity(viewW) ||
                float.IsNaN(viewH) || float.IsInfinity(viewH))
                return;

            float viewLeft = camera.Position.X - viewW / 2f;
            float viewRight = camera.Position.X + viewW / 2f;
            float viewTop = camera.Position.Y - viewH / 2f;
            float viewBottom = camera.Position.Y + viewH / 2f;

            int minTileX = (int)Math.Floor(viewLeft / TileSize) - extraChunks * Chunk.Size;
            int maxTileX = (int)Math.Floor(viewRight / TileSize) + extraChunks * Chunk.Size;
            int minTileY = (int)Math.Floor(viewTop / TileSize) - 1;
            int maxTileY = (int)Math.Floor(viewBottom / TileSize) + 1;

            int minChunkX = FloorDiv(minTileX, Chunk.Size);
            int maxChunkX = FloorDiv(maxTileX, Chunk.Size);
            int minChunkY = FloorDiv(minTileY, Chunk.Size);
            int maxChunkY = FloorDiv(maxTileY, Chunk.Size);

            for (int cy = minChunkY; cy <= maxChunkY; cy++)
            {
                for (int cx = minChunkX; cx <= maxChunkX; cx++)
                {
                    var chunk = chunkManager.GetOrCreateChunk(cx, cy);

                    DrawChunkCulled(
                        g,
                        chunk,
                        viewLeft,
                        viewTop,
                        viewRight,
                        viewBottom
                    );
                }
            }
        }

        // =====================================================
        // DRAW CHUNK (CULLING FINAL + GDI SAFE)
        // =====================================================
        private void DrawChunkCulled(
            Graphics g,
            Chunk chunk,
            float viewLeft,
            float viewTop,
            float viewRight,
            float viewBottom)
        {
            int baseX = chunk.ChunkX * Chunk.Size;
            int baseY = chunk.ChunkY * Chunk.Size;

            for (int y = 0; y < Chunk.Size; y++)
            {
                for (int x = 0; x < Chunk.Size; x++)
                {
                    var tile = chunk.Tiles[y, x];
                    if (tile == TileType.Empty)
                        continue;

                    int worldTileX = baseX + x;
                    int worldTileY = baseY + y;

                    float px = worldTileX * TileSize;
                    float py = worldTileY * TileSize;
                    float pr = px + TileSize;
                    float pb = py + TileSize;

                    // 🔴 viewport culling FINAL
                    if (pr < viewLeft || px > viewRight ||
                        pb < viewTop || py > viewBottom)
                        continue;

                    // 🔴 proteção GDI FINAL
                    if (float.IsNaN(px) || float.IsNaN(py) ||
                        float.IsInfinity(px) || float.IsInfinity(py))
                        continue;

                    Brush brush = tile switch
                    {
                        TileType.Grass => Brushes.LimeGreen,
                        TileType.Dirt => Brushes.SaddleBrown,
                        TileType.Stone => Brushes.Gray,
                        TileType.Water => Brushes.DeepSkyBlue,
                        _ => Brushes.Magenta
                    };

                    g.FillRectangle(
                        brush,
                        px,
                        py,
                        TileSize,
                        TileSize
                    );
                }
            }
        }

        // =====================================================
        // MATH HELPERS (OBRIGATÓRIOS PARA NEGATIVOS)
        // =====================================================
        private static int FloorDiv(int a, int b)
        {
            int r = a / b;
            if ((a ^ b) < 0 && a % b != 0)
                r--;
            return r;
        }

        private static int Mod(int a, int b)
        {
            int r = a % b;
            return r < 0 ? r + b : r;
        }
    }
}
