using UnityEngine;
using Photon.Pun;


public class ThirdPersonController : MonoBehaviour
{
    public float speed = 5f;
    public float mouseSensitivity = 200f;

    public Transform cameraPivot;
    public Transform cameraTransform;

    private CharacterController controller;
    private float yRotation = 0f;
    private PhotonView pv;

    void Start()
    {
        pv = GetComponent<PhotonView>();
        controller = GetComponent<CharacterController>();

            if (!pv.IsMine)
            {
                enabled = false;
            }
        
    }

    void Update()
    {
        // Camera rotation
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;

        yRotation += mouseX;
        cameraPivot.rotation = Quaternion.Euler(0f, yRotation, 0f);

        // Movement
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 move = cameraPivot.forward * v + cameraPivot.right * h;
        move.y = 0f;

        controller.Move(move * speed * Time.deltaTime);

        if (move != Vector3.zero)
        {
            transform.forward = move;
        }

        // Keep camera pivot on player
        cameraPivot.position = transform.position;
    }
}