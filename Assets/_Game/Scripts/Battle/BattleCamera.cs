using HoldYourGround.Content.Defs;
using Unity.Cinemachine;
using UnityEngine;

namespace HoldYourGround.Battle
{
    public class BattleCamera : MonoBehaviour
    {
        private CinemachineCamera virtualCamera;
        private BattleCameraDef settings;
        private CaveLayout cave;
        private CaveBackdrop backdrop;
        private BattleInput input;
        private float verticalVelocity;

        public void Init(CinemachineCamera virtualCamera, BattleCameraDef settings, CaveLayout cave, CaveBackdrop backdrop, BattleInput input)
        {
            this.virtualCamera = virtualCamera;
            this.settings = settings;
            this.cave = cave;
            this.backdrop = backdrop;
            this.input = input;
        }

        private void Update()
        {
            if (virtualCamera == null) return;
            Pan();
            Zoom();
        }

        private void Pan()
        {
            float direction = input.Pan;
            Vector2 pointer = input.PointerScreenPosition;
            // A pointer outside the window (editor panels, alt-tabbed) must not count as hugging an edge.
            bool pointerOnScreen = pointer.x >= 0f && pointer.x <= Screen.width && pointer.y >= 0f && pointer.y <= Screen.height;
            if (pointerOnScreen && pointer.x <= settings.EdgePanPixels) direction = -1f;
            if (pointerOnScreen && pointer.x >= Screen.width - settings.EdgePanPixels) direction = 1f;

            Vector3 position = virtualCamera.transform.position;
            position.x = Mathf.Clamp(position.x + direction * settings.PanSpeed * Time.deltaTime, settings.MinX, settings.MaxX);
            position.y = Mathf.SmoothDamp(position.y, cave.CenterAt(position.x + 0.5f), ref verticalVelocity, settings.SmoothTime);
            virtualCamera.transform.position = position;

            backdrop.Follow(position);
        }

        private void Zoom()
        {
            float scroll = input.Zoom;
            if (Mathf.Abs(scroll) < 0.01f) return;
            float size = virtualCamera.Lens.OrthographicSize - scroll * settings.ZoomSpeed;
            virtualCamera.Lens.OrthographicSize = Mathf.Clamp(size, settings.MinZoom, settings.MaxZoom);
        }
    }
}
