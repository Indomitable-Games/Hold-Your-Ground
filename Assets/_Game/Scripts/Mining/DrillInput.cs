using HoldYourGround.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HoldYourGround.Mining
{
    public class DrillInput : MonoBehaviour
    {
        private static readonly Vector2 Down = new(0f, -1f);

        [Header("Input Action Asset")]
        [SerializeField] private InputActionAsset playerControls;
        [SerializeField] private string actionMapName = "Player";
        [SerializeField] private string move = "Move";

        private InputAction moveAction;
        private Vector2 targetDirection = Down;
        private bool isTurning;
        private float maxTurnAngle;
        private float turnSpeed;

        public Vector2 MoveDirection { get; private set; } = Down;

        private void Awake()
        {
            maxTurnAngle = RunState.Current.Ship.TurnRadius;
            turnSpeed = RunState.Current.Ship.TurnSpeed;

            moveAction = playerControls.FindActionMap(actionMapName).FindAction(move);
            moveAction.performed += OnMovePerformed;
            moveAction.canceled += _ => isTurning = false;
        }

        private void OnEnable() => moveAction.Enable();
        private void OnDisable() => moveAction.Disable();

        private void FixedUpdate()
        {
            if (isTurning)
                MoveDirection = TurnTowardTarget();
        }

        private void OnMovePerformed(InputAction.CallbackContext context)
        {
            Vector2 input = context.ReadValue<Vector2>();
            if (input == Vector2.zero)
                return;

            // Angles are measured from straight down so the clamp is symmetric around the drill's natural heading.
            float angleFromDown = Mathf.Atan2(input.y, input.x) * Mathf.Rad2Deg - 270f;
            if (angleFromDown < -180f) angleFromDown += 360f;
            float clamped = Mathf.Clamp(angleFromDown, -maxTurnAngle, maxTurnAngle) + 270f;

            targetDirection = new Vector2(Mathf.Cos(clamped * Mathf.Deg2Rad), Mathf.Sin(clamped * Mathf.Deg2Rad));
            isTurning = true;
        }

        private Vector2 TurnTowardTarget()
        {
            float current = Mathf.Atan2(MoveDirection.y, MoveDirection.x) * Mathf.Rad2Deg;
            float target = Mathf.Atan2(targetDirection.y, targetDirection.x) * Mathf.Rad2Deg;

            if (Mathf.Abs(Mathf.DeltaAngle(current, target)) < 0.5f)
            {
                isTurning = false;
                return targetDirection;
            }

            float next = Mathf.LerpAngle(current, target, turnSpeed * Time.fixedDeltaTime);
            return new Vector2(Mathf.Cos(next * Mathf.Deg2Rad), Mathf.Sin(next * Mathf.Deg2Rad));
        }
    }
}
