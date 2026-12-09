using System;

namespace LevelG.Game.World
{
    public static class WorldGenerator
    {
        public static TileType[,] Generate(int width, int height, int seed)
        {
            var rng = new Random(seed);
            var map = new TileType[height, width];

            int seaLevel = height / 2;
            int baseSurface = seaLevel - 3;
            int currentSurface = baseSurface;

            for (int x = 0; x < width; x++)
            {
                currentSurface += rng.Next(-1, 2);
                currentSurface = Math.Clamp(currentSurface, baseSurface - 4, baseSurface + 4);

                for (int y = 0; y < height; y++)
                {
                    if (y < currentSurface)
                        map[y, x] = TileType.Empty;
                    else if (y == currentSurface)
                        map[y, x] = TileType.Grass;
                    else if (y < currentSurface + 4)
                        map[y, x] = TileType.Dirt;
                    else
                        map[y, x] = TileType.Stone;

                    if (y > currentSurface && y <= seaLevel && map[y, x] == TileType.Empty)
                        map[y, x] = TileType.Water;
                }
            }

            return map;
        }

        public static int GetSurfaceY(TileType[,] map, int x)
        {
            for (int y = 0; y < map.GetLength(0); y++)
            {
                if (map[y, x] == TileType.Grass)
                    return y;
            }

            return map.GetLength(0) / 2;
        }
    }
}
