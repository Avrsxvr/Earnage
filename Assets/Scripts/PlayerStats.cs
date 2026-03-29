using UnityEngine;
using Photon.Pun;


public class PlayerStats : MonoBehaviour
{
    public float maxHunger = 100f;
    public float hunger = 0f;

    public float totalTime = 120f; // 2 minutes (you can change to 7200 for 2 hours)
    public float currentTime;

    private PhotonView pv;

    void Start()
    {
        pv = GetComponent<PhotonView>();

        //if (!pv.IsMine)
        //{
        //    enabled = false;
        //    return;
        //}
        Debug.Log("Stats running...");

        currentTime = totalTime;
    }

    void Update()
    {
        // Decrease time
        currentTime -= Time.deltaTime;

        // Increase hunger
        hunger += Time.deltaTime * 2f; // speed of hunger

        // Clamp hunger
        hunger = Mathf.Clamp(hunger, 0, maxHunger);

        // Check lose condition
        if (hunger >= maxHunger || currentTime <= 0)
        {
            Debug.Log("GAME OVER");
        }

        // Debug display
        // Debug.Log("Time: " + Mathf.Ceil(currentTime) + " | Hunger: " + hunger);
    }

    // Call this when player eats
    public void Eat(float amount)
    {
        hunger -= amount;
        hunger = Mathf.Clamp(hunger, 0, maxHunger);

        Debug.Log("Ate food! Hunger: " + hunger);
    }
     
}