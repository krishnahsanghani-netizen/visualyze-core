using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using GLTFast;

/// <summary>
/// Loads a glTF model at startup and prepares it for interaction.
/// Finds interactable elements and sets them up for grabbing.
/// </summary>
public class ModelLoader : MonoBehaviour
{
    [Header("Model Settings")]
    [SerializeField] private string modelFileName = "duct_model.gltf";
    [SerializeField] private Transform modelRoot;

    [Header("Interaction Settings")]
    [Tooltip("Keywords to identify interactable elements (case-insensitive)")]
    [SerializeField] private string[] interactableKeywords = { "duct", "pipe", "equipment", "mechanical" };

    [Tooltip("If true, makes ALL mesh objects interactable")]
    [SerializeField] private bool makeAllMeshesInteractable = false;

    [Tooltip("Maximum number of elements to make interactable (0 = unlimited)")]
    [SerializeField] private int maxInteractables = 10;

    [Header("Debug")]
    [SerializeField] private bool createTestCubeIfLoadFails = true;
    [SerializeField] private bool logAllNodeNames = true;

    private GltfImport gltfImport;
    private List<GameObject> interactableObjects = new List<GameObject>();

    public IReadOnlyList<GameObject> InteractableObjects => interactableObjects;

    private void Start()
    {
        if (modelRoot == null)
        {
            modelRoot = transform;
        }

        StartCoroutine(LoadModel());
    }

    private IEnumerator LoadModel()
    {
        string modelPath;

#if UNITY_ANDROID && !UNITY_EDITOR
        modelPath = System.IO.Path.Combine(Application.streamingAssetsPath, modelFileName);
#else
        modelPath = System.IO.Path.Combine(Application.streamingAssetsPath, modelFileName);

        // Check if file exists in editor
        if (!System.IO.File.Exists(modelPath))
        {
            Debug.LogWarning($"[ModelLoader] File not found: {modelPath}");
            if (createTestCubeIfLoadFails)
            {
                CreateTestScene();
            }
            yield break;
        }
#endif

        Debug.Log($"[ModelLoader] Loading model from: {modelPath}");

        gltfImport = new GltfImport();

        // Use URI for proper loading on all platforms
        System.Uri uri = new System.Uri(modelPath);

        var loadTask = gltfImport.Load(uri);

        while (!loadTask.IsCompleted)
        {
            yield return null;
        }

        if (!loadTask.Result)
        {
            Debug.LogError($"[ModelLoader] Failed to load glTF from {modelPath}");
            if (createTestCubeIfLoadFails)
            {
                CreateTestScene();
            }
            yield break;
        }

        // Instantiate the model under modelRoot
        var instantiateTask = gltfImport.InstantiateMainSceneAsync(modelRoot);

        while (!instantiateTask.IsCompleted)
        {
            yield return null;
        }

        if (!instantiateTask.Result)
        {
            Debug.LogError("[ModelLoader] Failed to instantiate glTF scene");
            if (createTestCubeIfLoadFails)
            {
                CreateTestScene();
            }
            yield break;
        }

        Debug.Log("[ModelLoader] Model loaded successfully");

        // Log all nodes for debugging
        if (logAllNodeNames)
        {
            LogAllNodes(modelRoot, 0);
        }

        // Find and setup interactable elements
        SetupInteractables();
    }

    private void LogAllNodes(Transform parent, int depth)
    {
        string indent = new string(' ', depth * 2);
        bool hasMesh = parent.GetComponent<MeshRenderer>() != null;
        string meshIndicator = hasMesh ? " [MESH]" : "";
        Debug.Log($"[ModelLoader] {indent}{parent.name}{meshIndicator}");

        foreach (Transform child in parent)
        {
            LogAllNodes(child, depth + 1);
        }
    }

    private void SetupInteractables()
    {
        interactableObjects.Clear();
        int nodeIndex = 0;

        if (makeAllMeshesInteractable)
        {
            // Make all meshes interactable
            MeshRenderer[] allMeshes = modelRoot.GetComponentsInChildren<MeshRenderer>();
            foreach (var mesh in allMeshes)
            {
                if (maxInteractables > 0 && interactableObjects.Count >= maxInteractables)
                    break;

                SetupInteractable(mesh.gameObject, nodeIndex++);
            }
        }
        else
        {
            // Find elements matching keywords
            FindInteractablesRecursive(modelRoot, ref nodeIndex);
        }

        // Fallback: if nothing found, make first mesh interactable
        if (interactableObjects.Count == 0)
        {
            MeshRenderer firstMesh = modelRoot.GetComponentInChildren<MeshRenderer>();
            if (firstMesh != null)
            {
                Debug.LogWarning("[ModelLoader] No keyword matches found. Using first mesh as fallback.");
                SetupInteractable(firstMesh.gameObject, 0);
            }
        }

        Debug.Log($"[ModelLoader] Setup {interactableObjects.Count} interactable element(s)");
    }

    private void FindInteractablesRecursive(Transform parent, ref int nodeIndex)
    {
        foreach (Transform child in parent)
        {
            if (maxInteractables > 0 && interactableObjects.Count >= maxInteractables)
                return;

            // Check if name matches any keyword
            string nameLower = child.name.ToLowerInvariant();
            bool matches = false;

            foreach (string keyword in interactableKeywords)
            {
                if (nameLower.Contains(keyword.ToLowerInvariant()))
                {
                    matches = true;
                    break;
                }
            }

            // Only setup if it has a mesh
            if (matches && (child.GetComponent<MeshRenderer>() != null || child.GetComponent<MeshFilter>() != null))
            {
                SetupInteractable(child.gameObject, nodeIndex);
            }

            nodeIndex++;

            // Recurse into children
            FindInteractablesRecursive(child, ref nodeIndex);
        }
    }

    private void SetupInteractable(GameObject obj, int nodeIndex)
    {
        Debug.Log($"[ModelLoader] Setting up interactable: {obj.name}");

        // Add element identifier for proper tracking
        ElementIdentifier identifier = obj.GetComponent<ElementIdentifier>();
        if (identifier == null)
        {
            identifier = obj.AddComponent<ElementIdentifier>();
        }
        identifier.InitializeFromGltf(obj.name, nodeIndex);

        // Add collider if not present
        Collider existingCollider = obj.GetComponent<Collider>();
        if (existingCollider == null)
        {
            MeshFilter meshFilter = obj.GetComponent<MeshFilter>();
            if (meshFilter != null && meshFilter.sharedMesh != null)
            {
                // Use mesh collider for accurate collision, but make it convex for physics
                MeshCollider meshCollider = obj.AddComponent<MeshCollider>();
                meshCollider.convex = true;
                Debug.Log($"[ModelLoader] Added MeshCollider to: {obj.name}");
            }
            else
            {
                BoxCollider boxCollider = obj.AddComponent<BoxCollider>();
                boxCollider.size = Vector3.one * 0.5f;
                Debug.Log("[ModelLoader] Added default BoxCollider");
            }
        }

        // Add kinematic rigidbody for physics interactions
        Rigidbody rb = obj.GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = obj.AddComponent<Rigidbody>();
        }
        rb.isKinematic = true;
        rb.useGravity = false;

        // Add interactable marker component (legacy support)
        if (obj.GetComponent<InteractableElement>() == null)
        {
            obj.AddComponent<InteractableElement>();
        }

        // Try to set tag (may fail if tag doesn't exist)
        try
        {
            obj.tag = "Interactable";
        }
        catch
        {
            // Tag doesn't exist, that's fine - we use component detection
        }

        interactableObjects.Add(obj);
        Debug.Log($"[ModelLoader] Interactable setup complete: {obj.name} (ID: {identifier.BestName})");
    }

    /// <summary>
    /// Creates a test scene with multiple interactable objects for development.
    /// </summary>
    private void CreateTestScene()
    {
        Debug.Log("[ModelLoader] Creating test scene with multiple objects");

        // Create a duct-like shape
        CreateTestObject("Duct_01", new Vector3(0, 1.5f, 2f), new Vector3(2f, 0.3f, 0.3f), new Color(0.7f, 0.7f, 0.8f));

        // Create a second duct
        CreateTestObject("Duct_02", new Vector3(0, 1.5f, 3f), new Vector3(1.5f, 0.3f, 0.3f), new Color(0.6f, 0.6f, 0.9f));

        // Create a pipe
        CreateTestObject("Pipe_01", new Vector3(-1f, 1f, 2.5f), new Vector3(0.2f, 0.2f, 2f), new Color(0.4f, 0.7f, 0.4f));

        // Create equipment box
        CreateTestObject("Equipment_01", new Vector3(1.5f, 0.5f, 2f), new Vector3(0.8f, 1f, 0.8f), new Color(0.8f, 0.6f, 0.4f));
    }

    private void CreateTestObject(string name, Vector3 position, Vector3 scale, Color color)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = name;
        obj.transform.SetParent(modelRoot);
        obj.transform.localPosition = position;
        obj.transform.localScale = scale;

        Renderer renderer = obj.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material = new Material(Shader.Find("Standard"));
            renderer.material.color = color;
        }

        // Set up the element identifier with a "Revit-like" mark
        ElementIdentifier identifier = obj.AddComponent<ElementIdentifier>();
        identifier.revitMark = name;
        identifier.displayName = name.Replace("_", " ");

        SetupInteractable(obj, interactableObjects.Count);
    }

    /// <summary>
    /// Finds an interactable by name.
    /// </summary>
    public GameObject FindInteractable(string name)
    {
        foreach (var obj in interactableObjects)
        {
            ElementIdentifier identifier = obj.GetComponent<ElementIdentifier>();
            if (identifier != null && identifier.Matches(name))
            {
                return obj;
            }

            if (obj.name.ToLowerInvariant().Contains(name.ToLowerInvariant()))
            {
                return obj;
            }
        }
        return null;
    }
}

/// <summary>
/// Marker component for interactable elements.
/// </summary>
public class InteractableElement : MonoBehaviour
{
    /// <summary>
    /// Gets the best name for this element (uses ElementIdentifier if available).
    /// </summary>
    public string ElementName
    {
        get
        {
            ElementIdentifier identifier = GetComponent<ElementIdentifier>();
            if (identifier != null)
            {
                return identifier.BestName;
            }
            return gameObject.name;
        }
    }
}
