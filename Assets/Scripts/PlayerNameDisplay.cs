using UnityEngine;
using TMPro;
using Photon.Pun;

public class PlayerNameDisplay : MonoBehaviourPun
{
    public TextMeshProUGUI nameText; // Drag your TMP text here

    void Start()
    {
        if (nameText != null)
        {
            // --- GRAB THE NICKNAME FROM PHOTON ---
            nameText.text = photonView.Owner.NickName;
            
            // Optional: Make your own name a different color (Green)
            if (photonView.IsMine) nameText.color = Color.green;
        }
    }

    void Update()
    {
        // --- BILLBOARD EFFECT: Always face the camera ---
        if (Camera.main != null)
        {
            transform.LookAt(transform.position + Camera.main.transform.rotation * Vector3.forward,
                             Camera.main.transform.rotation * Vector3.up);
        }
    }
}
