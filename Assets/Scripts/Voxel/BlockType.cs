using UnityEngine;

public enum BlockType : byte
{
    Error = 255,
    Air = 0,
    Grass = 1,
    Stone = 2,
    Snow = 3,
    Leaves = 4,
    Wood = 5,
    Bedrock = 6,
    Ground = 7,
    Stone_2 = 8,
    Stone_3 = 9,

    // ---- Палитра palette.png (в порядке палитры) ----
    // камень
    StoneLight = 10,   // №1
    StoneMid = 11,     // №2
    StonePlinth = 12,  // №3
    Trim = 13,         // №4
    Plaster = 14,      // №5
    Tile = 15,         // №6
    TileDark = 16,     // №7
    TileLight = 17,    // №8
    Rock = 18,         // №9
    RockDark = 19,     // №10
    // дерево
    Wood_Pal = 20,     // №13 (имя Wood уже занято)
    WoodDark = 21,     // №14
    WindowFrame = 22,  // №15
    Floor = 23,        // №16
    Trunk = 24,        // №17
    // стекло
    Glass = 25,        // №20
    // листва и трава
    Grass_Pal = 26,    // №23 (Grass уже занято)
    GrassDark = 27,    // №24
    Leaves_Pal = 28,   // №25 (Leaves уже занято)
    LeavesDark = 29,   // №26
    LeavesLight = 30,  // №27
    // грунт
    Earth = 31,        // №30
    EarthDark = 32,    // №31
    Sand = 33,         // №32
    // вода
    Water = 34,        // №35
    WaterLight = 35,   // №36
}

public static class BlockTypeExtensions
{
    // Номер цвета в палитре (1..256, пиксель x = номер x+1) -> BlockType.
    // Чёрные номера дают Air.
    private static readonly BlockType[] PaletteToBlock = BuildPaletteMap();

    private static BlockType[] BuildPaletteMap()
    {
        var m = new BlockType[257]; // все Air по умолчанию
        m[1] = BlockType.StoneLight;
        m[2] = BlockType.StoneMid;
        m[3] = BlockType.StonePlinth;
        m[4] = BlockType.Trim;
        m[5] = BlockType.Plaster;
        m[6] = BlockType.Tile;
        m[7] = BlockType.TileDark;
        m[8] = BlockType.TileLight;
        m[9] = BlockType.Rock;
        m[10] = BlockType.RockDark;
        m[13] = BlockType.Wood_Pal;
        m[14] = BlockType.WoodDark;
        m[15] = BlockType.WindowFrame;
        m[16] = BlockType.Floor;
        m[17] = BlockType.Trunk;
        m[20] = BlockType.Glass;
        m[23] = BlockType.Grass_Pal;
        m[24] = BlockType.GrassDark;
        m[25] = BlockType.Leaves_Pal;
        m[26] = BlockType.LeavesDark;
        m[27] = BlockType.LeavesLight;
        m[30] = BlockType.Earth;
        m[31] = BlockType.EarthDark;
        m[32] = BlockType.Sand;
        m[35] = BlockType.Water;
        m[36] = BlockType.WaterLight;
        return m;
    }

    /// <summary>0 = пусто (в .vox), 1..256 = номер цвета палитры.</summary>
    public static BlockType FromPaletteNumber(int n)
        => (n >= 1 && n <= 256) ? PaletteToBlock[n] : BlockType.Air;

    public static Vector4 GetColor(this BlockType type)
    {
        return type switch
        {
            BlockType.Error => new Vector4(255, 0, 255, 255) / 255,
            BlockType.Air => new Vector4(0, 0, 0, 0) / 255,
            BlockType.Grass => new Vector4(0, 150, 0, 255) / 255,
            BlockType.Stone => new Vector4(128, 128, 128, 255) / 255,
            BlockType.Stone_2 => new Vector4(75, 75, 75, 255) / 255,
            BlockType.Stone_3 => new Vector4(47, 47, 47, 255) / 255,
            BlockType.Snow => new Vector4(255, 255, 255, 255) / 255,
            BlockType.Leaves => new Vector4(0, 125, 44, 255) / 255,
            BlockType.Ground => new Vector4(58, 35, 9, 255) / 255,
            BlockType.Wood => new Vector4(71, 36, 6, 255) / 255,
            BlockType.Bedrock => new Vector4(10, 10, 10, 255) / 255,

            // палитра
            BlockType.StoneLight => new Vector4(222, 211, 190, 255) / 255,
            BlockType.StoneMid => new Vector4(190, 177, 155, 255) / 255,
            BlockType.StonePlinth => new Vector4(150, 139, 124, 255) / 255,
            BlockType.Trim => new Vector4(240, 233, 218, 255) / 255,
            BlockType.Plaster => new Vector4(232, 224, 208, 255) / 255,
            BlockType.Tile => new Vector4(204, 98, 58, 255) / 255,
            BlockType.TileDark => new Vector4(158, 68, 42, 255) / 255,
            BlockType.TileLight => new Vector4(224, 124, 76, 255) / 255,
            BlockType.Rock => new Vector4(156, 152, 146, 255) / 255,
            BlockType.RockDark => new Vector4(122, 118, 114, 255) / 255,

            BlockType.Wood_Pal => new Vector4(150, 98, 58, 255) / 255,
            BlockType.WoodDark => new Vector4(108, 68, 40, 255) / 255,
            BlockType.WindowFrame => new Vector4(96, 66, 46, 255) / 255,
            BlockType.Floor => new Vector4(178, 134, 88, 255) / 255,
            BlockType.Trunk => new Vector4(106, 76, 52, 255) / 255,

            BlockType.Glass => new Vector4(64, 84, 104, 255) / 255,

            BlockType.Grass_Pal => new Vector4(118, 172, 76, 255) / 255,
            BlockType.GrassDark => new Vector4(90, 144, 64, 255) / 255,
            BlockType.Leaves_Pal => new Vector4(98, 160, 72, 255) / 255,
            BlockType.LeavesDark => new Vector4(52, 106, 52, 255) / 255,
            BlockType.LeavesLight => new Vector4(134, 188, 90, 255) / 255,

            BlockType.Earth => new Vector4(204, 136, 66, 255) / 255,
            BlockType.EarthDark => new Vector4(170, 104, 50, 255) / 255,
            BlockType.Sand => new Vector4(230, 208, 154, 255) / 255,

            BlockType.Water => new Vector4(58, 148, 138, 255) / 255,
            BlockType.WaterLight => new Vector4(110, 190, 174, 255) / 255,

            _ => new Vector4(255, 0, 255, 255) / 255,
        };
    }
}