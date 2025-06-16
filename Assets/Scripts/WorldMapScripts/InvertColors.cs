using UnityEngine;
using UnityEngine.UI;

public class InvertColors : MonoBehaviour
{
    public Image myImage;
    void Start()
    {
        InvertUIImage(myImage);
    }

    public void InvertUIImage(Image img)
{
    Texture2D originalTexture = img.sprite.texture;
    Texture2D invertedTexture = new Texture2D(originalTexture.width, originalTexture.height);

    for (int y = 0; y < originalTexture.height; y++)
    {
        for (int x = 0; x < originalTexture.width; x++)
        {
            Color pixel = originalTexture.GetPixel(x, y);
            Color invertedPixel = new Color(1 - pixel.r, 1 - pixel.g, 1 - pixel.b, pixel.a);
            invertedTexture.SetPixel(x, y, invertedPixel);
        }
    }

    invertedTexture.Apply();
    img.sprite = Sprite.Create(invertedTexture, new Rect(0, 0, invertedTexture.width, invertedTexture.height), new Vector2(0.5f, 0.5f));
}
}