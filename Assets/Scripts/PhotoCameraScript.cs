using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using NativeCameraNamespace;
using AWSSDK.Examples;

public class PhotoCameraScript : MonoBehaviour
{
    public RawImage imageDisplay;
    public Button backButton;
    public Button publishButton;

    public S3Example s3;

    private string currentImagePath;

    public void OpenCamera()
    {
        StartCoroutine(TakePhoto());
        imageDisplay.gameObject.SetActive(true);
        backButton.gameObject.SetActive(true);
        publishButton.gameObject.SetActive(true);
    }

    public void ClosePhoto()
    {
        backButton.gameObject.SetActive(false);
        publishButton.gameObject.SetActive(false);
        imageDisplay.gameObject.SetActive(false);
    }

    public void SavePhoto()
    {
        if (!string.IsNullOrEmpty(currentImagePath))
        {
            string photoFolder = Path.Combine(Application.persistentDataPath, "Photos");
            Directory.CreateDirectory(photoFolder);

            string uniqueFileName = $"photo_{DateTime.UtcNow.ToString("yyyyMMdd_HHmmssfff")}.jpg";
            string newImagePath = Path.Combine(photoFolder, uniqueFileName);

            File.Copy(currentImagePath, newImagePath);
            Debug.Log($"Photo saved at {newImagePath}");

            s3.PostObject(newImagePath);
            Debug.LogWarning("Photo saved at" + newImagePath);
        }
        else
        {
            Debug.LogWarning("No photo to save!");
        }
    }

    private IEnumerator TakePhoto()
    {
        yield return NativeCamera.RequestPermission(true);

        if (NativeCamera.Permission.Granted == NativeCamera.CheckPermission(true))
        {
            currentImagePath = Path.Combine(Application.temporaryCachePath, "capturedImage.jpg");
            NativeCamera.TakePicture((path) =>
            {
                if (!string.IsNullOrEmpty(path))
                {
                    Texture2D texture = NativeCamera.LoadImageAtPath(path, -1, false);
                    if (texture != null)
                    {
                        imageDisplay.texture = texture;
                        File.WriteAllBytes(currentImagePath, texture.EncodeToJPG());
                    }
                }
            });
        }
    }

}
