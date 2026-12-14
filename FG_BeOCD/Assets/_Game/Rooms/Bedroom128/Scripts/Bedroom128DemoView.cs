using UnityEngine;

namespace BeOCD
{
    [RequireComponent(typeof(Camera))]
    public sealed class Bedroom128DemoView : MonoBehaviour
    {
        private const float RoomAspect = 16f / 9f;
        private Camera roomCamera;

        private void OnEnable()
        {
            roomCamera = GetComponent<Camera>();
            FitToOutput();
        }

        private void LateUpdate()
        {
            FitToOutput();
        }

        private void FitToOutput()
        {
            RenderTexture target = roomCamera.targetTexture;
            int width = target != null ? target.width : Screen.width;
            int height = target != null ? target.height : Screen.height;
            if (width <= 0 || height <= 0)
                return;

            float outputAspect = (float)width / height;
            float viewportWidth = Mathf.Min(1f, RoomAspect / outputAspect);
            float viewportHeight = Mathf.Min(1f, outputAspect / RoomAspect);
            roomCamera.rect = new Rect((1f - viewportWidth) * 0.5f, (1f - viewportHeight) * 0.5f,
                viewportWidth, viewportHeight);
            roomCamera.aspect = RoomAspect;
        }
    }
}
