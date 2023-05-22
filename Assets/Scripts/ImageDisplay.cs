using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.IO;

public class ImageDisplay : MonoBehaviour
{
    public GameObject Photos; // Assign the parent object with the Grid Layout Group component in the Inspector
    public GameObject imagePrefab; // Assign an Image prefab with the desired RectTransform settings in the Inspector

    // Call this method to display the downloaded images
    public void DisplayDownloadedImages()
    {
        List<string> imagePaths = GetDownloadedImagePaths();

        foreach (string imagePath in imagePaths)
        {
            Sprite imageSprite = LoadSpriteFromPath(imagePath);
            if (imageSprite != null)
            {
                CreateImageUI(imageSprite);
            }
        }
    }

    private List<string> GetDownloadedImagePaths()
    {
        List<string> imagePaths = new List<string>();

        string[] files = Directory.GetFiles(Application.persistentDataPath);
        foreach (string file in files)
        {
            if (Path.GetExtension(file) == ".png" || Path.GetExtension(file) == ".jpg")
            {
                imagePaths.Add(file);
            }
        }

        return imagePaths;
    }

    private Sprite LoadSpriteFromPath(string imagePath)
    {
        Texture2D texture = LoadTextureFromFile(imagePath);

        if (texture != null)
        {
            return Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
        }

        return null;
    }

    private Texture2D LoadTextureFromFile(string filePath)
    {
        if (!File.Exists(filePath))
        {
            return null;
        }

        byte[] fileData = File.ReadAllBytes(filePath);

        Texture2D texture = new Texture2D(2, 2);
        if (texture.LoadImage(fileData))
        {
            return texture;
        }

        return null;
    }

    private void CreateImageUI(Sprite imageSprite)
    {
        GameObject newImageObject = Instantiate(imagePrefab, Photos.transform);
        Image newImage = newImageObject.GetComponent<Image>();

        if (newImage != null)
        {
            newImage.sprite = imageSprite;
        }

        // Set the size of the RectTransform to the desired maximum square space
        RectTransform rectTransform = newImageObject.GetComponent<RectTransform>();
        if (rectTransform != null)
        {
            float maxSize = 100.0f; // Replace with your desired maximum size
            rectTransform.sizeDelta = new Vector2(maxSize, maxSize);
        }

        // Set up the AspectRatioFitter component
        AspectRatioFitter aspectRatioFitter = newImageObject.GetComponent<AspectRatioFitter>();
        if (aspectRatioFitter != null)
        {
            aspectRatioFitter.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            aspectRatioFitter.aspectRatio = (float)imageSprite.texture.width / imageSprite.texture.height;
        }
    }


}
