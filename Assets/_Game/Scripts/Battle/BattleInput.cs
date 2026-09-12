using UnityEngine;
using UnityEngine.InputSystem;

namespace HoldYourGround.Battle
{
    // Action names must match the "Battle" map in _Game/Settings/InputSystem_Actions.inputactions.
    public class BattleInput : MonoBehaviour
    {
        private InputActionMap map;
        private InputAction point;
        private InputAction select;
        private InputAction command;
        private InputAction cancel;
        private InputAction pan;
        private InputAction zoom;

        public Vector2 PointerScreenPosition => point.ReadValue<Vector2>();
        public bool SelectPressed => select.WasPressedThisFrame();
        public bool CommandPressed => command.WasPressedThisFrame();
        public bool CancelPressed => cancel.WasPressedThisFrame();
        public float Pan => pan.ReadValue<float>();
        public float Zoom => zoom.ReadValue<float>();

        public void Init(InputActionAsset actions)
        {
            map = actions.FindActionMap("Battle", throwIfNotFound: true);
            point = map.FindAction("Point", throwIfNotFound: true);
            select = map.FindAction("Select", throwIfNotFound: true);
            command = map.FindAction("Command", throwIfNotFound: true);
            cancel = map.FindAction("Cancel", throwIfNotFound: true);
            pan = map.FindAction("Pan", throwIfNotFound: true);
            zoom = map.FindAction("Zoom", throwIfNotFound: true);
            map.Enable();
        }

        private void OnEnable() => map?.Enable();
        private void OnDisable() => map?.Disable();
    }
}
