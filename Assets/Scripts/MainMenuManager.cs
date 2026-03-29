using UnityEngine;
using TMPro;
using Photon.Pun;
using Photon.Realtime;
using ExitGames.Client.Photon;

public class MainMenuManager : MonoBehaviourPunCallbacks
{
    [Header("UI Panels")]
    public GameObject namePanel;      
    public GameObject avatarPanel;    

    [Header("Input Fields")]
    public TMP_InputField nameInputField; 

    [Header("Settings")]
    public string gameSceneName = "Demonstration"; 
    private int selectedAvatarIndex = 0; 

    void Start()
    {
        // 1. Initial panel setup
        if (namePanel != null) namePanel.SetActive(true);
        if (avatarPanel != null) avatarPanel.SetActive(false);

        // 2. Add Listener to Name Field so pressing "Enter" picks the name automatically
        if (nameInputField != null)
        {
            nameInputField.onEndEdit.AddListener(OnNameSubmitAction);
        }

        // 3. Connect to the Master Server
        Debug.Log("Connecting to Photon...");
        PhotonNetwork.ConnectUsingSettings();
    }

    // --- STEP 1: CALLED AUTO BY PRESSING "ENTER" OR MANUAL BY "NEXT" BUTTON ---
    private void OnNameSubmitAction(string text)
    {
        if (!string.IsNullOrWhiteSpace(text))
        {
            OnClickNext();
        }
    }

    public void OnClickNext()
    {
        if (string.IsNullOrWhiteSpace(nameInputField.text))
        {
            Debug.LogError("No name entered!");
            return;
        }

        // Set the nickname for Photon
        PhotonNetwork.NickName = nameInputField.text;
        Debug.Log("Nickname set to: " + PhotonNetwork.NickName);

        // SWITCH PANELS
        if (namePanel != null) namePanel.SetActive(false);
        if (avatarPanel != null) avatarPanel.SetActive(true);
    }

    // --- STEP 2: CALLED BY AVATAR BUTTONS ---
    public void OnSelectAvatar(int index)
    {
        selectedAvatarIndex = index;
        Debug.Log("Avatar " + index + " selected. Joining Game...");

        // Store this choice in Custom Properties
        Hashtable props = new Hashtable();
        props["AvatarSelection"] = selectedAvatarIndex;
        PhotonNetwork.LocalPlayer.SetCustomProperties(props);

        // --- NEW: AUTO JOIN IMMEDIATELY AFTER CLIKCING AVATAR ---
        OnClickJoin();
    }

    public void OnClickJoin()
    {
        Debug.Log("Joining Game as: " + PhotonNetwork.NickName);
        PhotonNetwork.JoinOrCreateRoom("Room1", new RoomOptions { MaxPlayers = 10 }, TypedLobby.Default);
    }

    public override void OnJoinedRoom()
    {
        Debug.Log("Room Joined! Loading Scene...");
        PhotonNetwork.LoadLevel(gameSceneName);
    }
}
