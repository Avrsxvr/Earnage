using UnityEngine;
using Photon.Pun;
using Photon.Realtime;

public class NetworkManager : MonoBehaviourPunCallbacks
{
    void Start()
    {
        Debug.Log("Connecting...");
        PhotonNetwork.ConnectUsingSettings();
    }

    public override void OnConnectedToMaster()
    {
        Debug.Log("Connected");

        PhotonNetwork.JoinOrCreateRoom("Room1",
            new RoomOptions { MaxPlayers = 10 },
            TypedLobby.Default);
    }

    public override void OnJoinedRoom()
    {
        Debug.Log("Joined Room");

        PhotonNetwork.Instantiate("Player",
            new Vector3(0, 2, 0),
            Quaternion.identity);
    }
}