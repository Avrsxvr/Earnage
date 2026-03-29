using UnityEngine;
using Photon.Pun;
using Photon.Realtime;

public class NetworkManager : MonoBehaviourPunCallbacks
{
    [Header("Player Settings")]
    public string defaultPrefabName = "Player"; // If you have only 1 player or it's a prefix

    void Start()
    {
        // 1. Sync scenes for better loading
        PhotonNetwork.AutomaticallySyncScene = true;

        // 2. Check if we already joined via the Main Menu scene
        if (PhotonNetwork.InRoom)
        {
            SpawnPlayerBySelection();
        }
    }

    public override void OnJoinedRoom()
    {
        // 3. Spawns for anyone joining manually later
        SpawnPlayerBySelection();
    }

    void SpawnPlayerBySelection()
    {
        // 4. Determine WHICH PREFAB TO SPAWN based on Avatar Selection
        string finalPrefabName = defaultPrefabName;

        // Check if the player chose an avatar in the Main Menu
        if (PhotonNetwork.LocalPlayer.CustomProperties.ContainsKey("AvatarSelection"))
        {
            int selectedIndex = (int)PhotonNetwork.LocalPlayer.CustomProperties["AvatarSelection"];
            
            // --- TIP: Name your prefabs in Resources as "Player_0", "Player_1", etc. ---
            // If you did that, the code below automatically picks the right one!
            finalPrefabName = defaultPrefabName + "_" + selectedIndex;
            
            Debug.Log("Spawning CUSTOM AVATAR: " + finalPrefabName);
        }
        else
        {
            Debug.Log("Spawning DEFAULT AVATAR: " + finalPrefabName);
        }

        // 5. Instantiate the player at spawn point
        PhotonNetwork.Instantiate(finalPrefabName, 
            new Vector3(0, 2, 0), 
            Quaternion.identity);

        Debug.Log("Player '" + PhotonNetwork.NickName + "' successfully spawned!");
    }
}