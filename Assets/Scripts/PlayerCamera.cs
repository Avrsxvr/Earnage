using UnityEngine;
using Photon.Pun;

public class PlayerCamera : MonoBehaviour
{
    void Start()
    {
        if (!GetComponentInParent<PhotonView>().IsMine)
        {
            GetComponent<Camera>().enabled = false;
        }
    }
}