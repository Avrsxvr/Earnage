using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public float timeLeft = 300f;
    public float hunger = 0f; // 0 = full, 100 = starving

    void Update()
    {
        // Hunger increases
        hunger += Time.deltaTime * 2f;

        if (hunger > 100) hunger = 100;

        // Time drain based on hunger
        float multiplier = 1f;

        if (hunger > 80) multiplier = 3f;
        else if (hunger > 50) multiplier = 2f;
        else if (hunger > 20) multiplier = 1.5f;

        // Time decreases
        timeLeft -= Time.deltaTime * multiplier;

        Debug.Log("Time: " + timeLeft + " | Hunger: " + hunger);

        if (timeLeft <= 0)
        {
            Debug.Log("Player Eliminated");
        }
    }

    public void AddTime(float amount)
    {
        timeLeft += amount;
    }

    public void EatFood(float amount)
    {
        hunger -= amount;
        if (hunger < 0) hunger = 0;
    }
}