using UnityEngine;

// Simple stand-in pixel art, drawn in code so the game is playable before the real art exists.
// To replace one, drop your own sprite into the matching slot on LevelRules (or the star and
// lock slots on MainMenu and LevelEndScreen). Nothing in here needs to be edited.
public static class PlaceholderArt
{
    static Sprite star, pacifier, nda, monkey, lockIcon, classroom, hideout;

    public static Sprite Star { get { if (star == null) star = FromMap("Placeholder Star", StarMap); return star; } }
    public static Sprite Pacifier { get { if (pacifier == null) pacifier = FromMap("Placeholder Pacifier", PacifierMap); return pacifier; } }
    public static Sprite Nda { get { if (nda == null) nda = FromMap("Placeholder NDA", NdaMap); return nda; } }
    public static Sprite Monkey { get { if (monkey == null) monkey = FromMap("Placeholder Monkey", MonkeyMap); return monkey; } }
    public static Sprite Lock { get { if (lockIcon == null) lockIcon = FromMap("Placeholder Lock", LockMap); return lockIcon; } }
    public static Sprite ClassroomBackground { get { if (classroom == null) classroom = PaintClassroom(); return classroom; } }
    public static Sprite HideoutBackground { get { if (hideout == null) hideout = PaintHideout(); return hideout; } }

    // --- Small sprites, one character per pixel ---
    // . clear   k outline   w white   y yellow   o orange   p pink   b blue
    // r red     n brown     t tan     g gray     d dark gray   l paper

    static readonly string[] StarMap =
    {
        "................",
        ".......kk.......",
        "......kyyk......",
        "......kyyk......",
        ".....kyyyyk.....",
        "kkkkkkyyyykkkkkk",
        "kyyyyyyyyyyyyyyk",
        ".kyyyyyyyyyyyyk.",
        "..kyyyyyyyyyyk..",
        "...kyyyyyyyyk...",
        "...kyyyyyyyyk...",
        "..kyyyyyyyyyyk..",
        "..kyyyykkyyyyk..",
        ".kyyykk..kkyyyk.",
        ".kkkk......kkkk.",
        "................",
    };

    static readonly string[] PacifierMap =
    {
        "................",
        ".....kkkkkk.....",
        "....kyyyyyyk....",
        "...kyykkkkyyk...",
        "...kyk....kyk...",
        "...kyk....kyk...",
        "...kyykkkkyyk...",
        ".kkkkyyyyyykkkk.",
        "kbbbbbbbbbbbbbbk",
        "kbwwbbbbbbbbbbbk",
        "kbbbbbbbbbbbbbbk",
        ".kkkkbbbbbbkkkk.",
        ".....kppppk.....",
        ".....kppppk.....",
        "......kppk......",
        ".......kk.......",
    };

    static readonly string[] NdaMap =
    {
        "................",
        "..kkkkkkkkkk....",
        "..kllllllllkk...",
        "..kllllllllklk..",
        "..klddddddlkkk..",
        "..kllllllllllk..",
        "..klddddddddlk..",
        "..kllllllllllk..",
        "..klddddddddlk..",
        "..kllllllllllk..",
        "..klddddllrrlk..",
        "..kllllllrrrrk..",
        "..klbbbblrrrrk..",
        "..kllllllrrllk..",
        "..kkkkkkkkkkkk..",
        "................",
    };

    static readonly string[] LockMap =
    {
        "................",
        ".....kkkkkk.....",
        "....kggggggk....",
        "...kggkkkkggk...",
        "...kgk....kgk...",
        "...kgk....kgk...",
        "..kkkkkkkkkkkk..",
        "..kyyyyyyyyyyk..",
        "..kyyyyyyyyyyk..",
        "..kyyyykkyyyyk..",
        "..kyyyykkyyyyk..",
        "..kyyyyykyyyyk..",
        "..kyyyyykyyyyk..",
        "..kyyyyyyyyyyk..",
        "..kkkkkkkkkkkk..",
        "................",
    };

    // Faces right
    static readonly string[] MonkeyMap =
    {
        "....................",
        "..........kkkkkk....",
        ".........knnnnnnk...",
        "..kk....knnttttnnk..",
        ".knnk...kntkttktnk..",
        ".knk....knttttttnk..",
        ".knk.....knttrrtk...",
        ".knk....kkknttkkk...",
        ".knnkkkknnnnnnnk....",
        "..knnnnnnnnnnnnnk...",
        "...kkknnnnnnnnnnk...",
        ".....knnnnnnnnnk....",
        ".....knnkkkkknnk....",
        ".....knk....knk.....",
        "....kknk...kknk.....",
        "....kkkk...kkkk.....",
    };

    static Color32 Lookup(char c)
    {
        switch (c)
        {
            case 'k': return new Color32(24, 20, 30, 255);
            case 'w': return new Color32(255, 255, 255, 255);
            case 'y': return new Color32(255, 206, 64, 255);
            case 'o': return new Color32(232, 140, 40, 255);
            case 'p': return new Color32(255, 150, 190, 255);
            case 'b': return new Color32(90, 170, 255, 255);
            case 'r': return new Color32(214, 60, 60, 255);
            case 'n': return new Color32(132, 86, 52, 255);
            case 't': return new Color32(226, 184, 142, 255);
            case 'g': return new Color32(160, 160, 172, 255);
            case 'd': return new Color32(84, 84, 98, 255);
            case 'l': return new Color32(246, 240, 224, 255);
            default:  return new Color32(0, 0, 0, 0);
        }
    }

    static Sprite FromMap(string name, string[] rows)
    {
        int height = rows.Length;
        int width = 0;
        for (int i = 0; i < rows.Length; i++) width = Mathf.Max(width, rows[i].Length);

        Color32[] pixels = new Color32[width * height];
        for (int y = 0; y < height; y++)
        {
            string row = rows[y];
            for (int x = 0; x < width; x++)
            {
                char c = x < row.Length ? row[x] : '.';
                pixels[(height - 1 - y) * width + x] = Lookup(c);   // textures start at the bottom row
            }
        }

        return MakeSprite(name, width, height, pixels);
    }

    static Sprite MakeSprite(string name, int width, int height, Color32[] pixels)
    {
        Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
        texture.name = name;
        texture.filterMode = FilterMode.Point;        // crisp pixels
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.SetPixels32(pixels);
        texture.Apply();

        Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.5f, 0.5f), 100f);
        sprite.name = name;
        return sprite;
    }

    // --- Backgrounds, 240 x 135 like the level 1 background ---

    const int BgWidth = 240;
    const int BgHeight = 135;

    // Fills a rectangle. x and y are measured from the top-left corner, like in a paint program.
    static void Fill(Color32[] pixels, int x, int y, int w, int h, Color32 color)
    {
        for (int yy = y; yy < y + h; yy++)
        {
            if (yy < 0 || yy >= BgHeight) continue;

            for (int xx = x; xx < x + w; xx++)
            {
                if (xx < 0 || xx >= BgWidth) continue;
                pixels[(BgHeight - 1 - yy) * BgWidth + xx] = color;
            }
        }
    }

    // Mixes a pixel toward a color (amount 0 to 1)
    static void Blend(Color32[] pixels, int x, int y, Color32 color, float amount)
    {
        if (x < 0 || x >= BgWidth || y < 0 || y >= BgHeight) return;

        int i = (BgHeight - 1 - y) * BgWidth + x;
        Color32 p = pixels[i];
        pixels[i] = new Color32(
            (byte)Mathf.RoundToInt(Mathf.Lerp(p.r, color.r, amount)),
            (byte)Mathf.RoundToInt(Mathf.Lerp(p.g, color.g, amount)),
            (byte)Mathf.RoundToInt(Mathf.Lerp(p.b, color.b, amount)),
            255);
    }

    // Test Day: a classroom with a blackboard, a clock and a row of desks
    static Sprite PaintClassroom()
    {
        Color32[] px = new Color32[BgWidth * BgHeight];

        Color32 wall = new Color32(204, 194, 164, 255);
        Color32 trim = new Color32(150, 130, 100, 255);
        Color32 floor = new Color32(128, 100, 72, 255);
        Color32 floorLine = new Color32(110, 84, 60, 255);
        Color32 wood = new Color32(112, 78, 46, 255);
        Color32 woodLight = new Color32(168, 126, 80, 255);
        Color32 board = new Color32(46, 80, 64, 255);
        Color32 chalk = new Color32(214, 224, 214, 255);
        Color32 dark = new Color32(40, 38, 48, 255);
        Color32 face = new Color32(240, 238, 226, 255);

        Fill(px, 0, 0, BgWidth, 100, wall);
        Fill(px, 0, 88, BgWidth, 3, trim);
        Fill(px, 0, 100, BgWidth, 35, floor);
        for (int x = 0; x < BgWidth; x += 24) Fill(px, x, 100, 1, 35, floorLine);

        // Door
        Fill(px, 8, 30, 26, 70, wood);
        Fill(px, 10, 32, 22, 68, woodLight);
        Fill(px, 28, 66, 2, 2, new Color32(232, 200, 90, 255));

        // Blackboard
        Fill(px, 48, 14, 144, 60, wood);
        Fill(px, 51, 17, 138, 54, board);
        Fill(px, 48, 74, 144, 3, woodLight);
        Fill(px, 60, 27, 52, 1, chalk);
        Fill(px, 60, 35, 74, 1, chalk);
        Fill(px, 60, 43, 40, 1, chalk);
        Fill(px, 60, 51, 62, 1, chalk);
        Fill(px, 150, 27, 26, 1, chalk);
        Fill(px, 150, 35, 18, 1, chalk);
        Fill(px, 156, 50, 12, 12, chalk);
        Fill(px, 158, 52, 8, 8, board);

        // Clock
        Fill(px, 206, 14, 18, 18, dark);
        Fill(px, 208, 16, 14, 14, face);
        Fill(px, 214, 18, 1, 6, dark);
        Fill(px, 215, 23, 4, 1, dark);

        // Desks
        for (int i = 0; i < 5; i++)
        {
            int x = 14 + i * 46;
            Fill(px, x, 106, 32, 5, woodLight);
            Fill(px, x + 2, 111, 2, 14, wood);
            Fill(px, x + 28, 111, 2, 14, wood);
        }

        return MakeSprite("Placeholder Classroom", BgWidth, BgHeight, px);
    }

    // Hostage Situation: a dark room with a barred window and one hanging lamp
    static Sprite PaintHideout()
    {
        Color32[] px = new Color32[BgWidth * BgHeight];

        Color32 wall = new Color32(36, 34, 50, 255);
        Color32 brick = new Color32(28, 26, 40, 255);
        Color32 floor = new Color32(24, 22, 30, 255);
        Color32 black = new Color32(12, 12, 18, 255);
        Color32 sky = new Color32(52, 66, 104, 255);
        Color32 moon = new Color32(222, 222, 192, 255);
        Color32 metal = new Color32(92, 92, 104, 255);
        Color32 light = new Color32(255, 228, 150, 255);
        Color32 crate = new Color32(98, 72, 46, 255);
        Color32 crateDark = new Color32(62, 46, 30, 255);

        Fill(px, 0, 0, BgWidth, 96, wall);
        for (int y = 8; y < 96; y += 12) Fill(px, 0, y, BgWidth, 1, brick);
        Fill(px, 0, 96, BgWidth, 39, floor);

        // Barred window with a moon
        Fill(px, 160, 18, 56, 40, black);
        Fill(px, 163, 21, 50, 34, sky);
        Fill(px, 196, 26, 8, 8, moon);
        for (int x = 172; x < 212; x += 10) Fill(px, x, 21, 2, 34, black);

        // Door
        Fill(px, 222, 40, 14, 56, black);
        Fill(px, 224, 42, 10, 54, new Color32(48, 42, 40, 255));

        // Crates
        Fill(px, 14, 70, 30, 26, crate);
        Fill(px, 14, 70, 30, 2, crateDark);
        Fill(px, 28, 70, 2, 26, crateDark);
        Fill(px, 42, 80, 22, 16, crate);
        Fill(px, 42, 80, 22, 2, crateDark);

        // Hanging lamp and its cone of light
        for (int y = 26; y < BgHeight; y++)
        {
            int half = 6 + Mathf.RoundToInt((y - 26) * 0.55f);
            for (int x = 79 - half; x <= 80 + half; x++) Blend(px, x, y, light, 0.14f);
        }

        Fill(px, 79, 0, 2, 17, black);
        Fill(px, 75, 17, 10, 3, metal);
        Fill(px, 72, 20, 16, 3, metal);
        Fill(px, 78, 23, 4, 3, light);

        return MakeSprite("Placeholder Hideout", BgWidth, BgHeight, px);
    }
}
