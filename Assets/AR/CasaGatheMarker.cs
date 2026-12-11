using UnityEngine;

internal sealed class CasaGatheMarker
{
    private const string Pattern = "1110100101100011010011100";
    private const int Width = 256;
    private byte[] pixels;
    private int[] queue;
    private readonly Vector2[] corners = new Vector2[4];

    internal bool Detect(Color32[] frame, int sourceWidth, int sourceHeight, int rotation,
        bool flip, float fieldOfView, float aspect, out Pose pose)
    {
        pose = default;
        bool sideways = rotation == 90 || rotation == 270;
        int height = Mathf.Clamp(Width * (sideways ? sourceWidth : sourceHeight) /
            (sideways ? sourceHeight : sourceWidth), 80, 400);
        int length = Width * height;
        if (pixels == null || pixels.Length != length)
        {
            pixels = new byte[length];
            queue = new int[length];
        }

        for (int y = 0; y < height; y++)
        for (int x = 0; x < Width; x++)
        {
            var uv = CameraUV((x + .5f) / Width, 1f - (y + .5f) / height, rotation, flip);
            int sx = Mathf.Clamp((int)(uv.x * sourceWidth), 0, sourceWidth - 1);
            int sy = Mathf.Clamp((int)(uv.y * sourceHeight), 0, sourceHeight - 1);
            Color32 color = frame[sx + sy * sourceWidth];
            pixels[x + y * Width] = color.r * 3 + color.g * 6 + color.b < 1000 ? (byte)1 : (byte)0;
        }

        for (int start = 0; start < length; start++)
        {
            if (pixels[start] != 1) continue;
            int count = 0;
            Enqueue(start, ref count);
            corners[0] = corners[1] = corners[2] = corners[3] = new Vector2(start % Width, start / Width);
            for (int i = 0; i < count; i++)
            {
                int index = queue[i], x = index % Width, y = index / Width;
                if (x > 0) Enqueue(index - 1, ref count);
                if (x < Width - 1) Enqueue(index + 1, ref count);
                if (y > 0) Enqueue(index - Width, ref count);
                if (y < height - 1) Enqueue(index + Width, ref count);
                var point = new Vector2(x,y);
                if (x + y < corners[0].x + corners[0].y) corners[0] = point;
                if (x - y > corners[1].x - corners[1].y) corners[1] = point;
                if (x + y > corners[2].x + corners[2].y) corners[2] = point;
                if (x - y < corners[3].x - corners[3].y) corners[3] = point;
            }
            if (count < 160 || count > length * .67f) continue;
            bool valid = true;
            for (int i = 0; i < 4; i++)
            {
                Vector2 corner = corners[i];
                valid &= corner.x > 1 && corner.y > 1 && corner.x < Width - 2 && corner.y < height - 2 &&
                    (corner - corners[(i + 1) % 4]).sqrMagnitude > 400;
            }
            if (!valid) continue;
            for (int turn = 0; turn < 4; turn++)
            {
                if (!Homography(corners[turn],corners[(turn+1)%4],corners[(turn+2)%4],corners[(turn+3)%4],
                    out var a, out var b, out var c) || !Matches(a,b,c,height)) continue;
                float tangent = Mathf.Tan(fieldOfView * Mathf.Deg2Rad * .5f);
                a = ToRay(a,height,aspect,tangent);
                b = ToRay(b,height,aspect,tangent);
                c = ToRay(c,height,aspect,tangent);
                float scale = .36f / (a.magnitude + b.magnitude);
                pose = new Pose(scale * (c + (a + b) * .5f),
                    Quaternion.LookRotation(-b,Vector3.Cross(a,b)));
                return true;
            }
        }
        return false;
    }

    internal static Vector2 CameraUV(float u, float v, int rotation, bool flip)
    {
        Vector2 uv = rotation switch
        {
            90 => new Vector2(1f-v,u),
            180 => new Vector2(1f-u,1f-v),
            270 => new Vector2(v,1f-u),
            _ => new Vector2(u,v)
        };
        if (flip) uv.y = 1f-uv.y;
        return uv;
    }

    private void Enqueue(int index, ref int count)
    {
        if (pixels[index] != 1) return;
        pixels[index] = 2;
        queue[count++] = index;
    }

    private bool Matches(Vector3 a, Vector3 b, Vector3 c, int height)
    {
        int errors = 0;
        for (int row = 0; row < 7; row++)
        for (int col = 0; col < 7; col++)
        {
            Vector3 sample = c + a * ((col + .5f) / 7f) + b * ((row + .5f) / 7f);
            if (sample.z <= 0) return false;
            int x = Mathf.RoundToInt(sample.x / sample.z), y = Mathf.RoundToInt(sample.y / sample.z);
            if (x < 0 || x >= Width || y < 0 || y >= height) return false;
            bool expected = row == 0 || row == 6 || col == 0 || col == 6 ||
                Pattern[(row - 1) * 5 + col - 1] == '1';
            if ((pixels[x + y * Width] != 0) != expected && ++errors > 1) return false;
        }
        return true;
    }

    private static Vector3 ToRay(Vector3 h, int height, float aspect, float tangent) =>
        new Vector3((h.x / Width * 2f - h.z) * tangent * aspect,
            (h.z - h.y / height * 2f) * tangent,h.z);

    private static bool Homography(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3,
        out Vector3 a, out Vector3 b, out Vector3 c)
    {
        Vector2 s = p0 - p1 + p2 - p3, d = p1 - p2, e = p3 - p2;
        float determinant = d.x * e.y - d.y * e.x;
        a = b = c = default;
        if (Mathf.Abs(determinant) < .001f) return false;
        float g = (s.x * e.y - s.y * e.x) / determinant;
        float h = (d.x * s.y - d.y * s.x) / determinant;
        a = new Vector3(p1.x * (1+g) - p0.x,p1.y * (1+g) - p0.y,g);
        b = new Vector3(p3.x * (1+h) - p0.x,p3.y * (1+h) - p0.y,h);
        c = new Vector3(p0.x,p0.y,1);
        return true;
    }
}
