using UnityEngine;
using UnityEngine.UI;

public class DestroyChildrenOnClick : MonoBehaviour
{
    public Button button; // Assign the Button in the Inspector
    public Transform parent; // Assign the parent object in the Inspector

    private void Start()
    {
        button.onClick.AddListener(DestroyChildren);
    }

    private void DestroyChildren()
    {
        foreach (Transform child in parent)
        {
            Destroy(child.gameObject);
        }
    }

    private void OnDestroy()
    {
        button.onClick.RemoveListener(DestroyChildren);
    }
}
