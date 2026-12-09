namespace LevelG.Game.World
{
    public static class TileDefinition
    {
        public static bool IsSolid(TileType type)
        {
            return type switch
            {
                TileType.Grass => true,
                TileType.Dirt => true,
                TileType.Stone => true,
                TileType.Sand => true,

                TileType.Water => false,
                TileType.Lava => false,

                _ => false
            };
        }
    }
}
