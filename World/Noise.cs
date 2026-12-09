using System;

namespace LevelG.Game.World
{
    public static class Noise
    {
        public static float ValueNoise(int x, int y, int seed)
        {
            int n = x + y * 57 + seed * 131;
            n = (n << 13) ^ n;
            return 1f - ((n * (n * n * 15731 + 789221) + 1376312589) & 0x7fffffff) / 1073741824f;
        }

        public static float SmoothNoise(float x, float y, int seed)
        {
            float corners =
                (ValueNoise((int)x - 1, (int)y - 1, seed) +
                 ValueNoise((int)x + 1, (int)y - 1, seed) +
                 ValueNoise((int)x - 1, (int)y + 1, seed) +
                 ValueNoise((int)x + 1, (int)y + 1, seed)) / 16;

            float sides =
                (ValueNoise((int)x - 1, (int)y, seed) +
                 ValueNoise((int)x + 1, (int)y, seed) +
                 ValueNoise((int)x, (int)y - 1, seed) +
                 ValueNoise((int)x, (int)y + 1, seed)) / 8;

            float center = ValueNoise((int)x, (int)y, seed) / 4;

            return corners + sides + center;
        }

        public static float InterpolatedNoise(float x, float y, int seed)
        {
            int ix = (int)x;
            float fx = x - ix;

            int iy = (int)y;
            float fy = y - iy;

            float v1 = SmoothNoise(ix, iy, seed);
            float v2 = SmoothNoise(ix + 1, iy, seed);
            float v3 = SmoothNoise(ix, iy + 1, seed);
            float v4 = SmoothNoise(ix + 1, iy + 1, seed);

            float i1 = Lerp(v1, v2, fx);
            float i2 = Lerp(v3, v4, fx);

            return Lerp(i1, i2, fy);
        }

        private static float Lerp(float a, float b, float t)
            => a + t * (b - a);
    }
}
