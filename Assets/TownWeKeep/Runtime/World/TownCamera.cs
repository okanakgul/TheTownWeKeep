using UnityEngine;
using UnityEngine.InputSystem;

namespace TownWeKeep
{
    internal sealed class TownCamera
    {
        private readonly Camera camera;
        private readonly float cellSize;
        private readonly Quaternion angle = Quaternion.Euler(53f, -24f, 0f);
        private Vector3 focus;

        public TownCamera(Camera camera, float cellSize)
        {
            this.camera = camera;
            this.cellSize = cellSize;
            camera.orthographic = true;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 220f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.55f, 0.64f, 0.59f);
            Reset();
        }

        public void Reset()
        {
            focus = new Vector3(15.7f * cellSize, 0f, 12.25f * cellSize);
            camera.orthographicSize = 17f;
            ApplyTransform();
        }

        public void Move(Keyboard keyboard, Mouse mouse, bool pointerOverUi, float elapsed)
        {
            Vector2 direction = Vector2.zero;
            if (keyboard != null)
            {
                if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
                    direction.x--;
                if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
                    direction.x++;
                if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed)
                    direction.y--;
                if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed)
                    direction.y++;
            }

            Vector3 right = angle * Vector3.right;
            Vector3 forward = Vector3.Cross(right, Vector3.up);
            Vector2 travel = Vector2.ClampMagnitude(direction, 1f) * camera.orthographicSize * elapsed;

            if (mouse != null && !pointerOverUi)
            {
                float scroll = mouse.scroll.ReadValue().y;
                float steps = InputSystem.settings.scrollDeltaBehavior == InputSettings.ScrollDeltaBehavior.UniformAcrossAllPlatforms
                    ? scroll
                    : scroll / 120f;
                camera.orthographicSize = Mathf.Clamp(camera.orthographicSize * Mathf.Pow(0.89f, steps), 5.5f, 24f);
                if (mouse.middleButton.isPressed)
                {
                    Vector2 drag = mouse.delta.ReadValue();
                    float unitsPerPixel = 2f * camera.orthographicSize / Mathf.Max(1, camera.pixelHeight);
                    travel -= new Vector2(drag.x, drag.y / Mathf.Sin(53f * Mathf.Deg2Rad)) * unitsPerPixel;
                }
            }

            focus += right * travel.x + forward * travel.y;
            focus.x = Mathf.Clamp(focus.x, 0f, TownSimulation.MapWidth * cellSize);
            focus.z = Mathf.Clamp(focus.z, 0f, TownSimulation.MapHeight * cellSize);
            ApplyTransform();
        }

        public bool TryGridPosition(Vector2 screenPosition, out int x, out int z)
        {
            var surface = new Plane(Vector3.up, Vector3.zero);
            Ray ray = PointerRay(screenPosition);
            if (!surface.Raycast(ray, out float distance))
            {
                x = 0;
                z = 0;
                return false;
            }

            Vector3 point = ray.GetPoint(distance);
            x = Mathf.FloorToInt(point.x / cellSize);
            z = Mathf.FloorToInt(point.z / cellSize);
            return true;
        }

        public Ray PointerRay(Vector2 screenPosition) => camera.ScreenPointToRay(screenPosition);

        private void ApplyTransform()
        {
            camera.transform.SetPositionAndRotation(focus - (angle * Vector3.forward) * 62f, angle);
        }
    }
}
