using UnityEngine;
using TMPro;

/// <summary>
/// Simple world-space UI for debugging in VR.
/// Shows edit count and last action.
/// </summary>
public class VRDebugUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private TMP_Text editCountText;

    [Header("Settings")]
    [SerializeField] private float distanceFromCamera = 2f;
    [SerializeField] private Vector3 offset = new Vector3(0, -0.5f, 0);

    private Camera mainCamera;
    private string lastStatus = "Ready";
    private float statusClearTime;

    private void Start()
    {
        mainCamera = Camera.main;

        // If no UI assigned, create simple world-space text
        if (statusText == null)
        {
            CreateSimpleUI();
        }

        UpdateUI();
    }

    private void Update()
    {
        // Position UI in front of camera
        if (mainCamera != null)
        {
            Vector3 targetPos = mainCamera.transform.position +
                               mainCamera.transform.forward * distanceFromCamera +
                               offset;
            transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * 5f);
            transform.LookAt(mainCamera.transform);
            transform.Rotate(0, 180, 0); // Face the camera
        }

        // Clear status after delay
        if (Time.time > statusClearTime && lastStatus != "Ready")
        {
            lastStatus = "Ready";
            UpdateUI();
        }
    }

    private void CreateSimpleUI()
    {
        // Create a simple 3D text object
        GameObject textObj = new GameObject("DebugText");
        textObj.transform.SetParent(transform);
        textObj.transform.localPosition = Vector3.zero;
        textObj.transform.localScale = Vector3.one * 0.01f;

        // Try to add TextMeshPro, fall back to legacy Text
        statusText = textObj.AddComponent<TextMeshPro>();
        if (statusText != null)
        {
            statusText.fontSize = 24;
            statusText.alignment = TextAlignmentOptions.Center;
            statusText.color = Color.white;
        }
    }

    public void ShowStatus(string message, float duration = 3f)
    {
        lastStatus = message;
        statusClearTime = Time.time + duration;
        UpdateUI();
        Debug.Log($"[VRDebugUI] {message}");
    }

    public void UpdateUI()
    {
        if (statusText != null)
        {
            int editCount = EditLogger.Instance != null ? EditLogger.Instance.EditCount : 0;
            statusText.text = $"Visualyze MVP\n{lastStatus}\nEdits: {editCount}";
        }

        if (editCountText != null)
        {
            int editCount = EditLogger.Instance != null ? EditLogger.Instance.EditCount : 0;
            editCountText.text = $"Edits: {editCount}";
        }
    }

    /// <summary>
    /// Call this when a grab starts.
    /// </summary>
    public void OnGrabStart(string objectName)
    {
        ShowStatus($"Grabbed: {objectName}");
    }

    /// <summary>
    /// Call this when a grab ends.
    /// </summary>
    public void OnGrabEnd(string objectName, Vector3 movement)
    {
        float distance = movement.magnitude;
        ShowStatus($"Moved: {objectName}\n({distance:F2}m)");
    }
}
