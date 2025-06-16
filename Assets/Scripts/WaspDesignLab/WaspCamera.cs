using UnityEngine;
using UnityEngine.UI;

public class WaspCamera : MonoBehaviour
{
    public Camera captureCamera; // Assign an off-screen camera
    public int width = 512;
    public int height = 512;

    public Texture2D CaptureAndShow()
    {
        // Create a RenderTexture
        RenderTexture rt = new RenderTexture(width, height, 16);
        captureCamera.targetTexture = rt;
        captureCamera.Render();

        // Copy the RenderTexture to a Texture2D
        Texture2D screenshot = new Texture2D(width, height, TextureFormat.RGB24, false);
        RenderTexture.active = rt;
        screenshot.ReadPixels(new Rect(0, 0, width, height), 0, 0);
        screenshot.Apply();

        // Cleanup
        captureCamera.targetTexture = null;
        RenderTexture.active = null;
        Destroy(rt);

        return screenshot; // Return the captured texture
    }
}
