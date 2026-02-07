using System;
using UnityEngine;

/// <summary>
/// Stores persistent element identification that survives glTF export/import.
/// This component bridges the gap between Revit element IDs and Unity objects.
/// </summary>
public class ElementIdentifier : MonoBehaviour
{
    [Header("Revit Identification")]
    [Tooltip("The original Revit element ID (if known)")]
    public string revitElementId;

    [Tooltip("The Mark parameter value from Revit")]
    public string revitMark;

    [Tooltip("User-friendly name for this element")]
    public string displayName;

    [Header("glTF Source Info")]
    [Tooltip("Original node name from glTF")]
    public string gltfNodeName;

    [Tooltip("Index in the glTF node hierarchy")]
    public int gltfNodeIndex = -1;

    /// <summary>
    /// Gets the best available name for logging/matching.
    /// Priority: revitMark > displayName > revitElementId > gltfNodeName > gameObject.name
    /// </summary>
    public string BestName
    {
        get
        {
            if (!string.IsNullOrEmpty(revitMark))
                return revitMark;
            if (!string.IsNullOrEmpty(displayName))
                return displayName;
            if (!string.IsNullOrEmpty(revitElementId))
                return revitElementId;
            if (!string.IsNullOrEmpty(gltfNodeName))
                return gltfNodeName;
            return gameObject.name;
        }
    }

    /// <summary>
    /// Initializes from glTF node data.
    /// </summary>
    public void InitializeFromGltf(string nodeName, int nodeIndex)
    {
        gltfNodeName = nodeName;
        gltfNodeIndex = nodeIndex;

        // Try to extract meaningful info from node name
        ParseNodeName(nodeName);
    }

    /// <summary>
    /// Attempts to parse Revit info from glTF node name.
    /// Different exporters use different naming conventions.
    /// </summary>
    private void ParseNodeName(string nodeName)
    {
        if (string.IsNullOrEmpty(nodeName))
            return;

        // Store original name
        displayName = nodeName;

        // SimLab format: often preserves Revit names like "Duct [12345]"
        // Try to extract element ID from brackets
        int bracketStart = nodeName.LastIndexOf('[');
        int bracketEnd = nodeName.LastIndexOf(']');
        if (bracketStart >= 0 && bracketEnd > bracketStart)
        {
            string potentialId = nodeName.Substring(bracketStart + 1, bracketEnd - bracketStart - 1);
            if (int.TryParse(potentialId, out _))
            {
                revitElementId = potentialId;
                displayName = nodeName.Substring(0, bracketStart).Trim();
            }
        }

        // Check for common Revit naming patterns
        // "Round Duct - 12x10" style
        if (nodeName.Contains("Duct") || nodeName.Contains("duct"))
        {
            // Keep as display name, it's descriptive
        }

        // Tridify format: may use "Type_ElementId" pattern
        string[] parts = nodeName.Split('_');
        if (parts.Length >= 2)
        {
            string lastPart = parts[parts.Length - 1];
            if (int.TryParse(lastPart, out _))
            {
                revitElementId = lastPart;
            }
        }
    }

    /// <summary>
    /// Checks if this element matches a given name/ID.
    /// </summary>
    public bool Matches(string searchTerm)
    {
        if (string.IsNullOrEmpty(searchTerm))
            return false;

        searchTerm = searchTerm.ToLowerInvariant();

        // Check all identifiers
        if (!string.IsNullOrEmpty(revitMark) &&
            revitMark.ToLowerInvariant().Contains(searchTerm))
            return true;

        if (!string.IsNullOrEmpty(revitElementId) &&
            revitElementId.ToLowerInvariant() == searchTerm)
            return true;

        if (!string.IsNullOrEmpty(displayName) &&
            displayName.ToLowerInvariant().Contains(searchTerm))
            return true;

        if (!string.IsNullOrEmpty(gltfNodeName) &&
            gltfNodeName.ToLowerInvariant().Contains(searchTerm))
            return true;

        if (gameObject.name.ToLowerInvariant().Contains(searchTerm))
            return true;

        return false;
    }
}
