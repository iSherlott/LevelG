using System;

namespace LevelG.Game.World
{
    public static class WorldChunkGenerator
    {
        // =========================
        // CONFIGURAÇÃO DO SPAWN
        // =========================
        private const int SpawnCenterX = 5000;
        private const int FlatHalfWidth = 50;

        // =========================
        // TERRENO
        // =========================
        private const int BaseSurfaceY = 0;
        private const int MountainAmplitude = 12;
        private const float TerrainFrequency = 0.05f;

        // =========================
        // CAVERNAS
        // =========================
        private const float CaveFrequency = 0.08f;
        private const float CaveThreshold = 0.35f;
        private const int CaveStartDepth = 4;

        public static void GenerateChunk(Chunk chunk, int worldHeight, int seed)
        {
            // =========================
            // BIOMA (simples por enquanto)
            // =========================
            chunk.Biome = (Math.Abs(chunk.ChunkX) % 4) switch
            {
                0 => BiomeType.Plains,
                1 => BiomeType.Forest,
                2 => BiomeType.Desert,
                _ => BiomeType.Snow
            };

            for (int lx = 0; lx < Chunk.Size; lx++)
            {
                int worldX = chunk.ChunkX * Chunk.Size + lx;

                // =========================
                // SUPERFÍCIE (MONTANHAS)
                // =========================
                int surfaceY;

                // Área plana do spawn
                if (worldX >= SpawnCenterX - FlatHalfWidth &&
                    worldX <= SpawnCenterX + FlatHalfWidth)
                {
                    surfaceY = BaseSurfaceY;
                }
                else
                {
                    float terrainNoise = Noise.InterpolatedNoise(
                        worldX * TerrainFrequency,
                        0,
                        seed
                    );

                    // noise positivo → sobe (Y negativo)
                    surfaceY = BaseSurfaceY - (int)(terrainNoise * MountainAmplitude);
                }

                for (int ly = 0; ly < Chunk.Size; ly++)
                {
                    int worldY = chunk.ChunkY * Chunk.Size + ly;

                    TileType tile;

                    // =========================
                    // CAMADAS BÁSICAS
                    // =========================
                    if (worldY < surfaceY)
                    {
                        tile = TileType.Empty;
                    }
                    else if (worldY == surfaceY)
                    {
                        tile = TileType.Grass;
                    }
                    else if (worldY <= surfaceY + 3)
                    {
                        tile = TileType.Dirt;
                    }
                    else
                    {
                        tile = TileType.Stone;
                    }

                    // =========================
                    // CAVERNAS (apenas subterrâneo)
                    // =========================
                    bool underground = worldY > surfaceY + CaveStartDepth;

                    if (underground && tile != TileType.Empty)
                    {
                        float caveNoise = Noise.InterpolatedNoise(
                            worldX * CaveFrequency,
                            worldY * CaveFrequency,
                            seed + 999
                        );

                        if (caveNoise > CaveThreshold)
                        {
                            tile = TileType.Empty;
                        }
                    }

                    chunk.Tiles[ly, lx] = tile;
                }
            }
        }
    }
}
