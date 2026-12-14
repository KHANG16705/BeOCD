using UnityEngine;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(Camera), typeof(PixelPerfectCamera))]
public sealed class BedroomDemoView : MonoBehaviour
{
    private const int ReferenceWidth = 640;
    private const int ReferenceHeight = 360;
    private const int MaximumPixelScale = 2;

    private Camera roomCamera;
    private PixelPerfectCamera pixelCamera;

    private void OnEnable()
    {
        roomCamera = GetComponent<Camera>();
        pixelCamera = GetComponent<PixelPerfectCamera>();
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

        pixelCamera.refResolutionX = Mathf.Clamp(width, 1, ReferenceWidth);

        // Pixel Perfect uses integer division by the reference size to choose its zoom.
        // This minimum reference height ensures it never chooses a third copy of a pixel.
        int minimumHeightForZoomCap = height / (MaximumPixelScale + 1) + 1;
        pixelCamera.refResolutionY = Mathf.Clamp(
            Mathf.Max(ReferenceHeight, minimumHeightForZoomCap), 1, Mathf.Max(1, height));
    }
}
