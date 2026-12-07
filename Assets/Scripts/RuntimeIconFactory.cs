using UnityEngine;

/// <summary>
/// Creates small UI sprites at runtime so the project does not depend on external image assets.
/// </summary>
public static class RuntimeIconFactory
{
    private const int Size = 128;
    private static Sprite authenticPiece;
    private static Sprite fakePiece;
    private static Sprite player;
    private static Sprite girlPlayer;

    public static Sprite AuthenticPiece
    {
        get { if (authenticPiece == null) authenticPiece = CreatePiece(false); return authenticPiece; }
    }

    public static Sprite FakePiece
    {
        get { if (fakePiece == null) fakePiece = CreatePiece(true); return fakePiece; }
    }

    public static Sprite Player
    {
        get { if (player == null) player = CreatePlayer(false); return player; }
    }

    public static Sprite GirlPlayer
    {
        get { if (girlPlayer == null) girlPlayer = CreatePlayer(true); return girlPlayer; }
    }

    private static Sprite MakeSprite(Color32[] pixels)
    {
        Texture2D texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
        texture.name = "MuseumRestorer_RuntimeIcon";
        texture.SetPixels32(pixels);
        texture.Apply();
        texture.filterMode = FilterMode.Bilinear;
        return Sprite.Create(texture, new Rect(0, 0, Size, Size), new Vector2(0.5f, 0.5f), Size);
    }

    private static Sprite CreatePiece(bool outlineOnly)
    {
        bool[,] mask = new bool[Size, Size];
        for (int y = 0; y < Size; y++)
        for (int x = 0; x < Size; x++)
        {
            bool body = x >= 27 && x <= 100 && y >= 27 && y <= 100;
            bool topTab = InCircle(x, y, 64, 23, 18);
            bool rightTab = InCircle(x, y, 105, 64, 18);
            bool bottomNotch = InCircle(x, y, 64, 101, 14);
            bool leftNotch = InCircle(x, y, 27, 64, 14);
            mask[x, y] = (body || topTab || rightTab) && !bottomNotch && !leftNotch;
        }

        Color32[] pixels = new Color32[Size * Size];
        Color32 white = new Color32(255, 255, 255, 255);
        for (int y = 0; y < Size; y++)
        for (int x = 0; x < Size; x++)
        {
            if (!mask[x, y]) continue;
            // Use a visibly thick contour: a 1-pixel edge becomes almost invisible
            // when the 128px sprite is scaled down into a small board cell.
            bool edge = false;
            if (outlineOnly)
            {
                const int outlineThickness = 7;
                for (int oy = -outlineThickness; oy <= outlineThickness && !edge; oy++)
                for (int ox = -outlineThickness; ox <= outlineThickness; ox++)
                {
                    int nx = x + ox;
                    int ny = y + oy;
                    if (nx < 0 || ny < 0 || nx >= Size || ny >= Size || !mask[nx, ny])
                    {
                        edge = true;
                        break;
                    }
                }
            }
            if (!outlineOnly || edge) pixels[y * Size + x] = white;
        }
        return MakeSprite(pixels);
    }

    private static Sprite CreatePlayer(bool girl)
    {
        Color32[] pixels = new Color32[Size * Size];
        Color32 white = new Color32(255, 255, 255, 255);
        for (int y = 0; y < Size; y++)
        for (int x = 0; x < Size; x++)
        {
            bool head = InCircle(x, y, 64, 96, 17);
            bool torso = DistanceToSegment(x, y, 64, 73, 64, 38) <= 8;
            bool leftArm = DistanceToSegment(x, y, 64, 66, 39, 49) <= 6;
            bool rightArm = DistanceToSegment(x, y, 64, 66, 89, 49) <= 6;
            bool skirt = girl && y >= 25 && y <= 48 && x >= 43 + (48-y)*0.45f && x <= 85 - (48-y)*0.45f;
            bool leftLeg = DistanceToSegment(x, y, 59, 27, 45, 10) <= 6;
            bool rightLeg = DistanceToSegment(x, y, 69, 27, 83, 10) <= 6;
            if (head || torso || leftArm || rightArm || skirt || leftLeg || rightLeg)
                pixels[y * Size + x] = white;
        }
        return MakeSprite(pixels);
    }

    private static bool InCircle(int x, int y, int cx, int cy, int radius)
    {
        int dx = x - cx;
        int dy = y - cy;
        return dx * dx + dy * dy <= radius * radius;
    }

    private static float DistanceToSegment(float px, float py, float ax, float ay, float bx, float by)
    {
        float dx = bx - ax;
        float dy = by - ay;
        float lengthSquared = dx * dx + dy * dy;
        float t = lengthSquared <= 0.0001f ? 0f :
            Mathf.Clamp01(((px - ax) * dx + (py - ay) * dy) / lengthSquared);
        float x = ax + t * dx;
        float y = ay + t * dy;
        float ox = px - x;
        float oy = py - y;
        return Mathf.Sqrt(ox * ox + oy * oy);
    }
}
