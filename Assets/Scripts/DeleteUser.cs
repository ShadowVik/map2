using UnityEngine;
using PlayFab;
using PlayFab.ClientModels;
using System.Collections.Generic;
using UnityEngine.UI;

public class DeleteUsers : MonoBehaviour
{
    public Button deleteAccountButton;
    public string userEmail = "USER_EMAIL";
    public string userPassword = "USER_PASSWORD";
    public string facebookAccessToken = "FACEBOOK_ACCESS_TOKEN";
    public string steamTicket = "STEAM_TICKET";
    public string customId = "GENERATED_CUSTOM_ID_FOR_GUEST";

    private string playFabId;

    void Start()
    {
        //LoginWithEmail();
        //LoginWithFacebook();
        //LoginWithSteam();
        //LoginAsGuest();
        deleteAccountButton.onClick.AddListener(DeleteUser);
    }

    private void LoginWithEmail()
    {
        var request = new LoginWithEmailAddressRequest
        {
            Email = userEmail,
            Password = userPassword
        };

        PlayFabClientAPI.LoginWithEmailAddress(request, OnLoginSuccess, OnLoginFailure);
    }

    private void LoginWithFacebook()
    {
        var request = new LoginWithFacebookRequest
        {
            AccessToken = facebookAccessToken,
            CreateAccount = true
        };

        PlayFabClientAPI.LoginWithFacebook(request, OnLoginSuccess, OnLoginFailure);
    }

    private void LoginWithSteam()
    {
        var request = new LoginWithSteamRequest
        {
            SteamTicket = steamTicket,
            CreateAccount = true
        };

        PlayFabClientAPI.LoginWithSteam(request, OnLoginSuccess, OnLoginFailure);
    }

    private void LoginAsGuest()
    {
        var request = new LoginWithCustomIDRequest
        {
            CustomId = customId,
            CreateAccount = true
        };

        PlayFabClientAPI.LoginWithCustomID(request, OnLoginSuccess, OnLoginFailure);
    }

    private void OnLoginSuccess(LoginResult result)
    {
        Debug.Log("Logged in successfully!");
        playFabId = result.PlayFabId;
        Debug.Log("PlayFab ID: " + playFabId);

        GetAccountInfo();
    }

    private void GetAccountInfo()
    {
        var request = new GetAccountInfoRequest
        {
            PlayFabId = playFabId
        };

        PlayFabClientAPI.GetAccountInfo(request, OnGetAccountInfoSuccess, OnGetAccountInfoFailure);
    }

    private void OnGetAccountInfoSuccess(GetAccountInfoResult result)
    {
        var accountInfo = result.AccountInfo;
        if (accountInfo.FacebookInfo != null)
        {
            Debug.Log("Logged in with Facebook. Facebook ID: " + accountInfo.FacebookInfo.FacebookId);
        }
        else if (accountInfo.SteamInfo != null)
        {
            Debug.Log("Logged in with Steam. Steam ID: " + accountInfo.SteamInfo.SteamId);
        }
        else if (accountInfo.CustomIdInfo != null)
        {
            Debug.Log("Logged in as a guest. Custom ID: " + accountInfo.CustomIdInfo.CustomId);
        }
        else
        {
            Debug.Log("Logged in with email. Email: " + accountInfo.PrivateInfo.Email);
        }
    }

    private void OnGetAccountInfoFailure(PlayFabError error)
    {
        Debug.LogError("Failed to get account info: " + error.GenerateErrorReport());
    }

    private void OnLoginFailure(PlayFabError error)
    {
        Debug.LogError("Failed to log in: " + error.GenerateErrorReport());
    }

    private void DeleteUser()
    {
        ExecuteCloudScriptRequest request = new ExecuteCloudScriptRequest()
        {
            FunctionName = "DeletePlayer",
            GeneratePlayStreamEvent = true, // Optional
            FunctionParameter = new { }, // Optional
            RevisionSelection = CloudScriptRevisionOption.Live
        };

        PlayFabClientAPI.ExecuteCloudScript(request, OnDeletePlayerSuccess, OnDeletePlayerFailure);
    }

    private void OnDeletePlayerSuccess(ExecuteCloudScriptResult result)
    {
        Debug.Log(result.FunctionResult);
    }

    private void OnDeletePlayerFailure(PlayFabError error)
    {
        Debug.LogError("Error deleting player account: " + error.GenerateErrorReport());
    }

}
