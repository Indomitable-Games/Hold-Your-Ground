using HoldYourGround.Core;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace HoldYourGround.Mining;

// The EdgeCollider2D is the drill bit's cutting outline: its points decide which tiles get mined.
[RequireComponent(typeof(Rigidbody2D), typeof(EdgeCollider2D), typeof(DrillInput))]
public class DrillController : MonoBehaviour
{
    private readonly TileMiner miner = new();
    private Rigidbody2D body;
    private DrillInput input;
    private Tilemap world;
    private float speed;
    private Vector2[] outlineLocal;
    private Vector2[] outlineWorld;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        input = GetComponent<DrillInput>();
        speed = RunState.Current.Ship.Speed;

        var outline = GetComponent<EdgeCollider2D>();
        outlineLocal = outline.points;
        for (int i = 0; i < outlineLocal.Length; i++)
            outlineLocal[i] += outline.offset;
        outlineWorld = new Vector2[outlineLocal.Length];
    }

    public void Init(Tilemap world) => this.world = world;

    private void FixedUpdate()
    {
        Vector2 direction = input.MoveDirection;
        body.linearVelocity = direction * speed;

        float angle = body.rotation;
        if (direction.sqrMagnitude > 0.01f)
        {
            angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + 90f;
            body.MoveRotation(angle);
        }

        Vector2 position = body.position;
        RunState.Current.DepthReached = Mathf.Min(RunState.Current.DepthReached, position.y);
        if (world == null) return;

        // From the body's pose, not the transform: with interpolation on, the transform lags the simulation.
        var toWorld = Matrix4x4.TRS(position, Quaternion.Euler(0f, 0f, angle), transform.lossyScale);
        for (int i = 0; i < outlineLocal.Length; i++)
            outlineWorld[i] = toWorld.MultiplyPoint3x4(outlineLocal[i]);

        var mined = miner.Mine(world, outlineWorld);
        for (int i = 0; i < mined.Count; i++)
            RunState.Current.AddMined(mined[i]);
    }
}
