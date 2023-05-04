using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using PlayFab;
using PlayFab.ClientModels;

public class LoginManager : MonoBehaviour
{
    public Button Camera;
    public Button loginButton;
    private string _playFabId;
    private string playFabId;

    public PlayerNameManager playerNameGenerator;
    public bool MethodHasFinishedExecuting { get; private set; }

    void Start()
    {
        // If PlayerPrefs has a saved customId, use it to log in and hide the button
        if (PlayerPrefs.HasKey("CustomId"))
        {
            loginButton.gameObject.SetActive(false);
            CheckCustomIdRequest(PlayerPrefs.GetString("CustomId"));
/*            playFabId = PlayerPrefs.GetString("CustomId");
            Debug.Log("The player's PlayFab ID is: " + playFabId);
            if (PlayFabClientAPI.IsClientLoggedIn())
            {
                bool LoggedClient = PlayFabClientAPI.IsClientLoggedIn();
                Debug.Log("The player's PlayFab ID is: " + playFabId);
            }
            else
            {
                Debug.Log("The player is not logged in to PlayFab.");
            }*/
            //LoginWithCustomId(PlayerPrefs.GetString("CustomId"));
            //loginButton.gameObject.SetActive(false);
        }
        else
        {
            loginButton.gameObject.SetActive(true);
        }
    }

    public void LoginButtonClicked()
    {
        // If PlayerPrefs doesn't have a saved customId, generate a new one
        if (!PlayerPrefs.HasKey("CustomId"))
        {
            string customId = System.Guid.NewGuid().ToString();
            PlayerPrefs.SetString("CustomId", customId);
            PlayerPrefs.Save();
        }

        LoginWithCustomId(PlayerPrefs.GetString("CustomId"));
    }

    private void LoginWithCustomId(string customId)
    {
        // Prepare the request
        var request = new LoginWithCustomIDRequest
        {
            CustomId = customId,
            CreateAccount = true,
            InfoRequestParameters = new GetPlayerCombinedInfoRequestParams
            {
                GetUserAccountInfo = true,
                GetPlayerProfile = true,
                GetPlayerStatistics = true,
                GetUserInventory = true,
                GetUserData = true,
                GetUserVirtualCurrency = true,
                GetUserReadOnlyData = true,
            },
        };

        // Send the request to PlayFab
        PlayFabClientAPI.LoginWithCustomID(request, OnLoginSuccess, OnLoginFailure);
    }

    private void CheckCustomIdRequest(string customId)
    {
        // Prepare the request
        var request = new LoginWithCustomIDRequest
        {
            CustomId = customId,
            CreateAccount = false,
            InfoRequestParameters = new GetPlayerCombinedInfoRequestParams
            {
                GetUserAccountInfo = true,
                GetPlayerProfile = true,
                GetPlayerStatistics = true,
                GetUserInventory = true,
                GetUserData = true,
                GetUserVirtualCurrency = true,
                GetUserReadOnlyData = true,
            },
        };

        // Send the request to PlayFab
        PlayFabClientAPI.LoginWithCustomID(request, AccountExists, OnLoginFailure);
    }

    private void AccountExists(LoginResult result)
    {
        _playFabId = result.PlayFabId;
        Debug.Log("Logged in as guest with PlayFab ID: " + _playFabId);

        // Handle additional logic after successful login, such as loading scenes or updating UI
        //LoginWithCustomId(PlayerPrefs.GetString("CustomId"));
        //Camera.gameObject.SetActive(true);
        MethodHasFinishedExecuting = true;
    }

    private void OnLoginSuccess(LoginResult result)
    {
        _playFabId = result.PlayFabId;
        Debug.Log("Logged in as guest with PlayFab ID: " + _playFabId);
        // Handle additional logic after successful login, such as loading scenes or updating UI
        //playerNameGenerator.SetRandomPlayerName();
        // Retrieve the player's display name
        PlayFabClientAPI.GetPlayerProfile(new GetPlayerProfileRequest(), result =>
        {
            string playerName = result.PlayerProfile.DisplayName;
            Debug.Log("Player name: " + playerName);
            // Display the player name in your Unity scene
        }, error => {
            Debug.LogError(error.GenerateErrorReport());
        });
        loginButton.gameObject.SetActive(false);
        //Camera.gameObject.SetActive(true);
        MethodHasFinishedExecuting = true;
    }

    private void OnLoginFailure(PlayFabError error)
    {
        loginButton.gameObject.SetActive(true);
        Debug.LogError("Login failed with error: " + error.GenerateErrorReport());
    }
}
