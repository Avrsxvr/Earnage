using UnityEngine;
using Photon.Pun;

public class ChatProximity : MonoBehaviourPun
{
    public float listenDistance = 5f;

    // This is called by the ChatManager UI to broadcast the message
    public void Broadcast(string message)
    {
        // Simply call the RPC on this player's PhotonView
        photonView.RPC("RPC_HandleProximityChat", RpcTarget.All, message);
    }

    [PunRPC]
    void RPC_HandleProximityChat(string message)
    {
        // First, find who "WE" are (the local player on this computer)
        GameObject localPlayer = FindMyLocalPlayer();
        if (localPlayer == null) return;

        // Calculate distance between THS specific player (the one who sent the message) 
        // and OUR local player (the one who is listening)
        float distance = Vector3.Distance(transform.position, localPlayer.transform.position);

        if (distance <= listenDistance)
        {
            Debug.Log(">>> Range OK (" + distance + "m). Showing Chat: " + message);
            // If we are close enough, tell the UI to spawn the bubble!
            if (ChatManager.Instance != null)
            {
                ChatManager.Instance.AddMessageToUI(message);
            }
        }
        else
        {
            Debug.Log(">>> Too Far (" + distance + "m). Ignoring Chat: " + message);
        }
    }

    private GameObject FindMyLocalPlayer()
    {
        foreach (GameObject p in GameObject.FindGameObjectsWithTag("Player"))
        {
            PhotonView pv = p.GetComponent<PhotonView>();
            if (pv != null && pv.IsMine) return p;
        }
        return null; // Local player not found yet
    }
}
