using UnityEngine;

namespace HoldYourGround.Shared.Utilities;

public static class GroundProbe2D
{
    public static bool IsGrounded(Collider2D collider, LayerMask groundLayer, float probeDown = 0.2f, float probeThickness = 0.1f)
    {
        if (!collider) return false;
        Bounds b = collider.bounds;
        var origin = new Vector2(b.center.x, b.min.y);
        var size = new Vector2(b.size.x * 0.9f, probeThickness);
        return Physics2D.BoxCast(origin, size, 0f, Vector2.down, probeDown, groundLayer).collider != null;
    }

    public static bool WallAhead(Collider2D collider, float directionX, LayerMask wallLayer, float probeDistance = 0.1f)
    {
        if (!collider) return false;
        Bounds b = collider.bounds;
        var origin = new Vector2(directionX > 0 ? b.max.x : b.min.x, b.center.y);
        var size = new Vector2(0.2f, b.size.y * 0.9f);
        return Physics2D.BoxCast(origin, size, 0f, Vector2.right * directionX, probeDistance, wallLayer).collider != null;
    }
}
