using UnityEngine;

namespace HoldYourGround.Shared.Utilities;

public static class Geometry2D
{
    public static bool SegmentIntersectsRect(Vector2 a, Vector2 b, Rect rect)
    {
        if (rect.Contains(a) || rect.Contains(b)) return true;

        var topLeft = new Vector2(rect.xMin, rect.yMax);
        var topRight = new Vector2(rect.xMax, rect.yMax);
        var bottomRight = new Vector2(rect.xMax, rect.yMin);
        var bottomLeft = new Vector2(rect.xMin, rect.yMin);

        return SegmentsIntersect(a, b, topLeft, topRight)
            || SegmentsIntersect(a, b, topRight, bottomRight)
            || SegmentsIntersect(a, b, bottomRight, bottomLeft)
            || SegmentsIntersect(a, b, bottomLeft, topLeft);
    }

    public static bool SegmentsIntersect(Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4)
    {
        Vector2 d1 = p2 - p1;
        Vector2 d2 = p4 - p3;
        float det = d1.x * d2.y - d1.y * d2.x;
        if (Mathf.Approximately(det, 0f)) return false;

        Vector2 d3 = p1 - p3;
        float t = (d2.x * d3.y - d2.y * d3.x) / det;
        float u = (d1.x * d3.y - d1.y * d3.x) / det;
        return t >= 0f && t <= 1f && u >= 0f && u <= 1f;
    }
}
