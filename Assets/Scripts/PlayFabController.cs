using System;
using UnityEngine;
using PlayFab;
using PlayFab.ClientModels;
using System.Collections;
using TMPro;

public class PlayFabController : MonoBehaviour
{
    public static PlayFabController Instance;
    public PlayerNameManager playerNameManager;
    public LoginManager LoginScript;

    public TMP_Text welcomeTxt;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void Start()
    {
        Debug.Log("PlayFabController started.");
        StartCoroutine(WaitForOtherScript());
    }

    IEnumerator WaitForOtherScript()
    {
        Debug.Log("Waiting for LoginScript to finish executing.");
        yield return new WaitUntil(() => LoginScript.MethodHasFinishedExecuting);
        // Code to execute after the other script's method has finished executing
        Debug.Log("LoginScript finished executing.");
        GetAccountInfo();
    }

    public void GetAccountInfo()
    {
        PlayFabClientAPI.GetAccountInfo(new GetAccountInfoRequest(),
            result =>
            {
                Debug.Log("Account info retrieved successfully.");
                //welcomeTxt = 
                if (string.IsNullOrEmpty(result.AccountInfo.TitleInfo.DisplayName))
                {
                    playerNameManager.GenerateAndSetUniquePlayerName();
                }
                welcomeTxt.text = "Welcome, " + result.AccountInfo.TitleInfo.DisplayName + "!";
            },
            error =>
            {
                Debug.LogError("Failed to get account info: " + error.GenerateErrorReport());
            });
    }

    public void SetUniquePlayerDisplayName(string playerName, Action<string> onSuccess, Action<string> onError)
    {
        var request = new UpdateUserTitleDisplayNameRequest { DisplayName = playerName };
        PlayFabClientAPI.UpdateUserTitleDisplayName(request,
            result =>
            {
                Debug.Log("Player display name updated successfully: " + result.DisplayName);
                onSuccess?.Invoke(result.DisplayName);
                GetAccountInfo();
            },
            error =>
            {
                Debug.LogError("Failed to update player display name: " + error.GenerateErrorReport());
                onError?.Invoke(error.ErrorMessage);
            });
    }
}
