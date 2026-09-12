using HoldYourGround.Core;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace HoldYourGround.Mining
{
    [RequireComponent(typeof(Rigidbody2D), typeof(EdgeCollider2D), typeof(DrillInput))]
    public class DrillController : MonoBehaviour
    {
        private Rigidbody2D body;
        private EdgeCollider2D outline;
        private DrillInput input;
        private Tilemap world;
        private float speed;
        private Vector2[] outlineWorld;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            outline = GetComponent<EdgeCollider2D>();
            input = GetComponent<DrillInput>();
            speed = RunState.Current.Ship.Speed;
            outlineWorld = new Vector2[outline.pointCount];
        }

        public void Init(Tilemap world) => this.world = world;

        private void FixedUpdate()
        {
            Vector2 direction = input.MoveDirection;
            body.linearVelocity = direction * speed;

            if (direction.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + 90f);

            RunState.Current.DepthReached = Mathf.Min(RunState.Current.DepthReached, transform.position.y);
            MineUnderDrill();
        }

        private void MineUnderDrill()
        {
            if (world == null) return;

            Vector2[] local = outline.points;
            for (int i = 0; i < local.Length; i++)
                outlineWorld[i] = transform.TransformPoint(local[i]);

            foreach (var resource in TileMiner.Mine(world, outlineWorld))
                RunState.Current.AddMined(resource);
        }
    }
}
