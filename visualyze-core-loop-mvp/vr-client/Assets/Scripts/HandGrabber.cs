using UnityEngine;

/// <summary>
/// Detects pinch gestures and handles grab/release of interactable objects.
/// Attach to each hand (LeftHand, RightHand) with OVRHand component.
/// </summary>
public class HandGrabber : MonoBehaviour
{
    [Header("Hand Settings")]
    [SerializeField] private OVRHand ovrHand;
    [SerializeField] private OVRSkeleton ovrSkeleton;

    [Header("Grab Settings")]
    [SerializeField] private float grabRadius = 0.1f;
    [SerializeField] private LayerMask interactableLayer = ~0; // All layers by default

    [Header("Visual Feedback")]
    [SerializeField] private Material selectedMaterial;
    [SerializeField] private Material defaultMaterial;

    // Grab state
    private GameObject grabbedObject;
    private Transform originalParent;
    private Vector3 originalPosition;
    private Material originalMaterial;
    private bool wasPinching;

    // Finger tip tracking
    private Transform indexFingerTip;

    private void Start()
    {
        if (ovrHand == null)
        {
            ovrHand = GetComponent<OVRHand>();
        }

        if (ovrSkeleton == null)
        {
            ovrSkeleton = GetComponent<OVRSkeleton>();
        }

        if (ovrHand == null)
        {
            Debug.LogError("[HandGrabber] OVRHand component not found!");
            enabled = false;
        }
    }

    private void Update()
    {
        if (ovrHand == null || !ovrHand.IsTracked)
        {
            return;
        }

        // Get index finger tip position
        Vector3 fingerTipPosition = GetIndexFingerTipPosition();

        // Check pinch state
        bool isPinching = ovrHand.GetFingerIsPinching(OVRHand.HandFinger.Index);

        // Pinch started
        if (isPinching && !wasPinching)
        {
            TryGrab(fingerTipPosition);
        }
        // Pinch ended
        else if (!isPinching && wasPinching)
        {
            TryRelease();
        }
        // While pinching, update grabbed object position
        else if (isPinching && grabbedObject != null)
        {
            UpdateGrabbedObjectPosition(fingerTipPosition);
        }

        wasPinching = isPinching;
    }

    private Vector3 GetIndexFingerTipPosition()
    {
        // Try to get the actual finger tip bone position
        if (ovrSkeleton != null && ovrSkeleton.IsInitialized)
        {
            var bones = ovrSkeleton.Bones;
            foreach (var bone in bones)
            {
                if (bone.Id == OVRSkeleton.BoneId.Hand_IndexTip)
                {
                    return bone.Transform.position;
                }
            }
        }

        // Fallback to hand position with offset
        return transform.position + transform.forward * 0.1f;
    }

    private void TryGrab(Vector3 grabPosition)
    {
        // Sphere overlap check for nearby interactables
        Collider[] colliders = Physics.OverlapSphere(grabPosition, grabRadius, interactableLayer);

        GameObject closestInteractable = null;
        float closestDistance = float.MaxValue;

        foreach (Collider col in colliders)
        {
            // Check for interactable component or tag
            InteractableElement interactable = col.GetComponent<InteractableElement>();
            bool hasTag = col.CompareTag("Interactable");

            if (interactable != null || hasTag)
            {
                float distance = Vector3.Distance(grabPosition, col.transform.position);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestInteractable = col.gameObject;
                }
            }
        }

        if (closestInteractable != null)
        {
            GrabObject(closestInteractable);
        }
    }

    private void GrabObject(GameObject obj)
    {
        Debug.Log($"[HandGrabber] Grabbing: {obj.name}");

        grabbedObject = obj;
        originalParent = obj.transform.parent;
        originalPosition = obj.transform.position;

        // Parent to hand for movement
        obj.transform.SetParent(transform);

        // Apply visual feedback
        ApplySelectedMaterial(obj);

        // Disable physics while grabbed
        Rigidbody rb = obj.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
        }

        // Notify debug UI
        VRDebugUI debugUI = FindObjectOfType<VRDebugUI>();
        if (debugUI != null)
        {
            debugUI.OnGrabStart(obj.name);
        }
    }

    private void TryRelease()
    {
        if (grabbedObject == null)
        {
            return;
        }

        Debug.Log($"[HandGrabber] Releasing: {grabbedObject.name}");

        Vector3 newPosition = grabbedObject.transform.position;

        // Unparent
        grabbedObject.transform.SetParent(originalParent);

        // Restore material
        RestoreOriginalMaterial(grabbedObject);

        // Log the edit
        string elementName = grabbedObject.name;
        InteractableElement interactable = grabbedObject.GetComponent<InteractableElement>();
        if (interactable != null)
        {
            elementName = interactable.ElementName;
        }

        // Only log if position actually changed
        if (Vector3.Distance(originalPosition, newPosition) > 0.001f)
        {
            if (EditLogger.Instance != null)
            {
                EditLogger.Instance.LogEdit(elementName, originalPosition, newPosition);
            }

            // Notify debug UI
            VRDebugUI debugUI = FindObjectOfType<VRDebugUI>();
            if (debugUI != null)
            {
                debugUI.OnGrabEnd(elementName, newPosition - originalPosition);
            }
        }

        grabbedObject = null;
    }

    private void UpdateGrabbedObjectPosition(Vector3 fingerTipPosition)
    {
        // Object follows the hand (already parented, so this is automatic)
        // But we could add smoothing or constraints here if needed
    }

    private void ApplySelectedMaterial(GameObject obj)
    {
        Renderer renderer = obj.GetComponent<Renderer>();
        if (renderer != null && selectedMaterial != null)
        {
            originalMaterial = renderer.material;
            renderer.material = selectedMaterial;
        }
    }

    private void RestoreOriginalMaterial(GameObject obj)
    {
        Renderer renderer = obj.GetComponent<Renderer>();
        if (renderer != null && originalMaterial != null)
        {
            renderer.material = originalMaterial;
            originalMaterial = null;
        }
    }

    private void OnDrawGizmosSelected()
    {
        // Visualize grab radius in editor
        Gizmos.color = Color.yellow;
        Vector3 pos = Application.isPlaying ? GetIndexFingerTipPosition() : transform.position;
        Gizmos.DrawWireSphere(pos, grabRadius);
    }
}
