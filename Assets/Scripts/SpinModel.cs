using UnityEngine;

public class SpinModel : MonoBehaviour
{
    public float speed = 50f;

    void Update()
    {
        // Rotate around Y axis continuously
        transform.Rotate(0f, speed * Time.deltaTime, 0f);
    }
}
