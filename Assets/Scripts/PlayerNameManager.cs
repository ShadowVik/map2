using System.Collections;
using UnityEngine;

public class PlayerNameManager : MonoBehaviour
{
    public int nameLength = 8;

    public void GenerateAndSetUniquePlayerName()
    {
        string generatedName = GenerateRandomName(nameLength);
        SetDisplayName(generatedName);
    }

    private string GenerateRandomName(int numberLength)
    {
        string[] names = new string[]
        {
        "Alice", "Bob", "Remus", "Eve", "Grace", "Carol", "Marius", "Cosmin", "Leonard", "Olivia"
        };

        string numbers = "0123456789";
        char[] randomNumber = new char[numberLength];
        System.Random random = new System.Random();

        for (int i = 0; i < numberLength; i++)
        {
            randomNumber[i] = numbers[random.Next(numbers.Length)];
        }

        return names[random.Next(names.Length)] + new string(randomNumber);
    }


    private void SetDisplayName(string playerName)
    {
        PlayFabController.Instance.SetUniquePlayerDisplayName(
            playerName,
            uniqueName =>
            {
                Debug.Log("Unique player name set: " + uniqueName);
            },
            error =>
            {
                HandleError(playerName, error);
            });
    }

    private void HandleError(string playerName, string error)
    {
        if (error.Contains("NameNotAvailable"))
        {
            string newGeneratedName = GenerateRandomName(nameLength);
            SetDisplayName(newGeneratedName);
        }
        else
        {
            Debug.LogError("Error setting player name: " + error);
        }
    }
}
