using UnityEngine;
using UnityEngine.UI;

public class AvatarSelector : MonoBehaviour
{
    [Header("Avatar Prefabs")]
    public GameObject femalePrefab;
    public GameObject malePrefab;

    [Header("Display Settings")]
    public RawImage displayImage;     
    public float rotationSpeed = 50f;

    [Header("Buttons")]
    public Button jassyButton;
    public Button jamesButton;

    private GameObject currentModel;
    private Camera modelCamera;
    private RenderTexture renderTexture;
    private Transform modelStage;

    void Start()
    {
        SetupModelStage();

        jassyButton.onClick.AddListener(() => SpawnAvatar(femalePrefab));
        jamesButton.onClick.AddListener(() => SpawnAvatar(malePrefab));

        // Show female model by default
        SpawnAvatar(femalePrefab);
    }

    void SetupModelStage()
    {
        modelStage = new GameObject("ModelStage").transform;
        // Base stage position
        modelStage.position = new Vector3(0, -100, 0);

        renderTexture = new RenderTexture(1920, 1080, 24);
        renderTexture.antiAliasing = 4;

        GameObject camObj = new GameObject("ModelCamera");
        camObj.transform.SetParent(modelStage);
        
        // Adjust camera to frame the new spawn position correctly
        // Based on your screenshot's framing
        camObj.transform.localPosition = new Vector3(0, 0.7f, 1.5f);
        camObj.transform.localRotation = Quaternion.Euler(0, 180, 0);

        modelCamera = camObj.AddComponent<Camera>();
        modelCamera.targetTexture = renderTexture;
        modelCamera.clearFlags = CameraClearFlags.SolidColor;
        modelCamera.backgroundColor = new Color(0, 0, 0, 0);
        modelCamera.cullingMask = LayerMask.GetMask("Default");
        modelCamera.fieldOfView = 40;
        modelCamera.nearClipPlane = 0.1f;

        // Keep the extra light for better character visibility
        GameObject lightObj = new GameObject("ModelLight");
        lightObj.transform.SetParent(modelStage);
        lightObj.transform.localPosition = new Vector3(0, 2f, 2f);
        lightObj.transform.localRotation = Quaternion.Euler(30, 180, 0);
        Light stageLight = lightObj.AddComponent<Light>();
        stageLight.type = LightType.Directional;
        stageLight.intensity = 1.5f;

        displayImage.texture = renderTexture;
    }

    void SpawnAvatar(GameObject avatarPrefab)
    {
        if (currentModel != null)
        {
            Destroy(currentModel);
        }

        // --- UPDATED COORDINATES FROM SCREENSHOT ---
        Vector3 spawnPos = new Vector3(0, -100.6f, -2.7f);
        
        currentModel = Instantiate(avatarPrefab, spawnPos, Quaternion.identity);
        currentModel.AddComponent<SpinModel>().speed = rotationSpeed;
    }

    void OnDestroy()
    {
        if (renderTexture != null)
        {
            renderTexture.Release();
        }
    }
}
