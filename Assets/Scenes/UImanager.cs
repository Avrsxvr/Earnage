using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Photon.Pun;

public class UImanager : MonoBehaviour
{
    public TextMeshProUGUI timeText;
    public Slider hungerBar;

    private PlayerStats playerStats;

    void Start()
{
    InvokeRepeating("FindPlayer", 0f, 1f);
}

    void FindPlayer()
    {
        if (playerStats != null) return;

        foreach (PlayerStats ps in FindObjectsOfType<PlayerStats>())
        {
            if (ps.GetComponent<PhotonView>().IsMine)
            {
                playerStats = ps;
                Debug.Log("Player found!");
                CancelInvoke();
                break;
            }
        }
    }

    void Update()
    {
        if (playerStats == null) return;

        timeText.text = "Time: " + Mathf.Ceil(playerStats.currentTime);
        hungerBar.value = playerStats.hunger;
    }
}