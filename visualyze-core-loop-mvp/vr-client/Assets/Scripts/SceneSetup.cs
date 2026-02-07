using UnityEngine;

/// <summary>
/// Handles runtime scene setup when OVRCameraRig isn't available in editor.
/// Attach to an empty GameObject in the scene.
/// </summary>
public class SceneSetup : MonoBehaviour
{
    [Header("Prefab References (Optional)")]
    [SerializeField] private GameObject ovrCameraRigPrefab;

    [Header("Scene Objects")]
    [SerializeField] private Transform modelRoot;
    [SerializeField] private Light directionalLight;

    [Header("Settings")]
    [SerializeField] private bool createDebugUI = true;
    [SerializeField] private bool setupHandGrabbersAutomatically = true;

    private void Awake()
    {
        SetupScene();
    }

    private void SetupScene()
    {
        // Ensure we have a ModelRoot
        if (modelRoot == null)
        {
            GameObject root = GameObject.Find("ModelRoot");
            if (root == null)
            {
                root = new GameObject("ModelRoot");
                root.transform.position = Vector3.zero;
            }
            modelRoot = root.transform;
        }

        // Ensure we have a light
        if (directionalLight == null && FindObjectOfType<Light>() == null)
        {
            GameObject lightObj = new GameObject("Directional Light");
            directionalLight = lightObj.AddComponent<Light>();
            directionalLight.type = LightType.Directional;
            directionalLight.intensity = 1f;
            lightObj.transform.rotation = Quaternion.Euler(50, -30, 0);
        }

        // Ensure EditLogger exists
        if (EditLogger.Instance == null)
        {
            GameObject loggerObj = new GameObject("EditLogger");
            loggerObj.AddComponent<EditLogger>();
        }

        // Ensure ModelLoader exists
        if (FindObjectOfType<ModelLoader>() == null)
        {
            GameObject loaderObj = new GameObject("ModelLoader");
            ModelLoader loader = loaderObj.AddComponent<ModelLoader>();
            // ModelLoader will find ModelRoot on its own
        }

        // Create debug UI
        if (createDebugUI && FindObjectOfType<VRDebugUI>() == null)
        {
            GameObject uiObj = new GameObject("VRDebugUI");
            uiObj.AddComponent<VRDebugUI>();
        }

        // Setup hand grabbers if OVRCameraRig exists
        if (setupHandGrabbersAutomatically)
        {
            SetupHandGrabbers();
        }
    }

    private void SetupHandGrabbers()
    {
        // Find OVRCameraRig
        GameObject cameraRig = GameObject.Find("OVRCameraRig");
        if (cameraRig == null)
        {
            Debug.Log("[SceneSetup] OVRCameraRig not found. Hand grabbers need manual setup or will be added when rig is available.");
            return;
        }

        // Find hand anchors
        Transform leftHand = cameraRig.transform.Find("TrackingSpace/LeftHandAnchor");
        Transform rightHand = cameraRig.transform.Find("TrackingSpace/RightHandAnchor");

        if (leftHand != null && leftHand.GetComponent<HandGrabber>() == null)
        {
            leftHand.gameObject.AddComponent<HandGrabber>();
            Debug.Log("[SceneSetup] Added HandGrabber to LeftHandAnchor");
        }

        if (rightHand != null && rightHand.GetComponent<HandGrabber>() == null)
        {
            rightHand.gameObject.AddComponent<HandGrabber>();
            Debug.Log("[SceneSetup] Added HandGrabber to RightHandAnchor");
        }
    }

    /// <summary>
    /// Creates a floor plane for visual reference.
    /// </summary>
    [ContextMenu("Create Floor Plane")]
    public void CreateFloor()
    {
        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.name = "Floor";
        floor.transform.position = Vector3.zero;
        floor.transform.localScale = new Vector3(10, 1, 10);

        Renderer renderer = floor.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material = new Material(Shader.Find("Standard"));
            renderer.material.color = new Color(0.3f, 0.3f, 0.3f);
        }
    }
}
