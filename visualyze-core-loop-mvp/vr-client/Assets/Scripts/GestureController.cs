using UnityEngine;

/// <summary>
/// Handles special gestures for undo and other actions.
/// Detects thumbs-up gesture on left hand for undo.
/// </summary>
public class GestureController : MonoBehaviour
{
    [Header("Hand References")]
    [SerializeField] private OVRHand leftHand;
    [SerializeField] private OVRHand rightHand;

    [Header("Undo Settings")]
    [Tooltip("Time window for double-pinch to trigger undo")]
    [SerializeField] private float doublePinchWindow = 0.5f;

    [Tooltip("Use thumbs-up gesture instead of double-pinch")]
    [SerializeField] private bool useThumbsUpForUndo = true;

    [Header("Debug")]
    [SerializeField] private bool showDebugLogs = false;

    private float lastLeftPinchTime;
    private bool wasThumbsUp;
    private VRDebugUI debugUI;

    private void Start()
    {
        // Find hands if not assigned
        if (leftHand == null || rightHand == null)
        {
            FindHands();
        }

        debugUI = FindObjectOfType<VRDebugUI>();
    }

    private void FindHands()
    {
        OVRHand[] hands = FindObjectsOfType<OVRHand>();
        foreach (var hand in hands)
        {
            if (hand.HandType == OVRHand.Hand.HandLeft)
                leftHand = hand;
            else if (hand.HandType == OVRHand.Hand.HandRight)
                rightHand = hand;
        }
    }

    private void Update()
    {
        if (useThumbsUpForUndo)
        {
            CheckThumbsUpGesture();
        }
        else
        {
            CheckDoublePinchGesture();
        }

        // Also check for controller B button as fallback
        CheckControllerUndo();
    }

    private void CheckThumbsUpGesture()
    {
        if (leftHand == null || !leftHand.IsTracked)
            return;

        // Check if hand is in a thumbs-up pose
        // This is approximate - thumb extended, other fingers closed
        bool isThumbsUp = IsThumbsUpPose(leftHand);

        if (isThumbsUp && !wasThumbsUp)
        {
            // Thumbs up just started
            TriggerUndo();
        }

        wasThumbsUp = isThumbsUp;
    }

    private bool IsThumbsUpPose(OVRHand hand)
    {
        // Check finger pinch states as proxy for finger curl
        // In thumbs-up: index, middle, ring, pinky are curled (would trigger pinch-like state)
        // thumb is extended

        // This is a simplification - proper implementation would check bone rotations
        bool indexCurled = hand.GetFingerPinchStrength(OVRHand.HandFinger.Index) > 0.7f;
        bool middleCurled = hand.GetFingerPinchStrength(OVRHand.HandFinger.Middle) > 0.7f;

        // If index and middle are "pinching" (curled toward palm) but not touching thumb,
        // and confidence is high, assume thumbs up
        float confidence = hand.GetFingerConfidence(OVRHand.HandFinger.Thumb);

        // Alternative: check if hand is making a fist but thumb is out
        // For MVP, use a simple heuristic
        bool fingersCurled = indexCurled && middleCurled;

        // Make sure we're not actively pinching (which would be a grab)
        bool notPinching = !hand.GetFingerIsPinching(OVRHand.HandFinger.Index);

        return fingersCurled && notPinching && confidence > 0.5f;
    }

    private void CheckDoublePinchGesture()
    {
        if (leftHand == null || !leftHand.IsTracked)
            return;

        bool isPinching = leftHand.GetFingerIsPinching(OVRHand.HandFinger.Index);

        if (isPinching)
        {
            float timeSinceLastPinch = Time.time - lastLeftPinchTime;

            if (timeSinceLastPinch < doublePinchWindow && timeSinceLastPinch > 0.1f)
            {
                // Double pinch detected
                TriggerUndo();
                lastLeftPinchTime = 0; // Reset to prevent triple-trigger
            }
            else
            {
                lastLeftPinchTime = Time.time;
            }
        }
    }

    private void CheckControllerUndo()
    {
        // B button on right controller or Y on left for undo
        if (OVRInput.GetDown(OVRInput.Button.Two)) // B or Y button
        {
            TriggerUndo();
        }
    }

    private void TriggerUndo()
    {
        if (EditLogger.Instance != null && EditLogger.Instance.CanUndo)
        {
            bool success = EditLogger.Instance.Undo();

            if (success && debugUI != null)
            {
                debugUI.ShowStatus("Undo!", 2f);
            }

            if (showDebugLogs)
            {
                Debug.Log("[GestureController] Undo triggered");
            }
        }
        else
        {
            if (debugUI != null)
            {
                debugUI.ShowStatus("Nothing to undo", 2f);
            }
        }
    }

    /// <summary>
    /// Manually trigger undo (can be called from UI button).
    /// </summary>
    public void ManualUndo()
    {
        TriggerUndo();
    }
}
