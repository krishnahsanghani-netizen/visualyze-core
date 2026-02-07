using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>
/// Logs edit events to a JSON file for synchronization with Revit.
/// Supports undo functionality and maintains edit history.
/// </summary>
public class EditLogger : MonoBehaviour
{
    public static EditLogger Instance { get; private set; }

    [Header("Settings")]
    [SerializeField] private string fileName = "visualyze_edits.json";
    [SerializeField] private bool logToConsole = true;
    [SerializeField] private int maxUndoSteps = 20;

    [Header("Coordinate System")]
    [Tooltip("How to export coordinates for Revit")]
    [SerializeField] private CoordinateExportMode coordinateMode = CoordinateExportMode.UnityNative;

    public enum CoordinateExportMode
    {
        UnityNative,        // Export as-is (Y-up)
        ConvertToRevit      // Convert to Revit coordinates (Z-up)
    }

    private string FilePath => Path.Combine(Application.persistentDataPath, fileName);
    private EditLogFile editLog;
    private Stack<UndoAction> undoStack = new Stack<UndoAction>();

    public event Action<EditEntry> OnEditLogged;
    public event Action OnEditUndone;

    private void Awake()
    {
        // Singleton setup
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Load existing edits or create new log
        LoadOrCreateEditLog();
    }

    private void LoadOrCreateEditLog()
    {
        if (File.Exists(FilePath))
        {
            try
            {
                string json = File.ReadAllText(FilePath);
                editLog = JsonUtility.FromJson<EditLogFile>(json);

                if (editLog == null || editLog.edits == null)
                {
                    editLog = new EditLogFile();
                }

                Debug.Log($"[EditLogger] Loaded {editLog.edits.Count} existing edits from {FilePath}");
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[EditLogger] Failed to load existing edits: {e.Message}. Creating new log.");
                editLog = new EditLogFile();
            }
        }
        else
        {
            editLog = new EditLogFile();
            Debug.Log($"[EditLogger] Created new edit log at {FilePath}");
        }
    }

    /// <summary>
    /// Logs an edit event for an element movement.
    /// </summary>
    public void LogEdit(string elementName, Vector3 originalPosition, Vector3 newPosition)
    {
        // Convert coordinates if needed
        float[] origPos = ConvertPosition(originalPosition);
        float[] newPos = ConvertPosition(newPosition);

        EditEntry entry = new EditEntry
        {
            element_name = elementName,
            original_position = origPos,
            new_position = newPos,
            timestamp = DateTime.UtcNow.ToString("o")
        };

        editLog.edits.Add(entry);

        // Store undo action
        GameObject target = FindObjectByName(elementName);
        if (target != null)
        {
            UndoAction undo = new UndoAction
            {
                targetObject = target,
                previousPosition = originalPosition,
                editIndex = editLog.edits.Count - 1
            };

            undoStack.Push(undo);
            TrimUndoStackIfNeeded();
        }

        SaveEditLog();

        if (logToConsole)
        {
            Debug.Log($"[EditLogger] Logged edit: {elementName} moved from {originalPosition} to {newPosition}");
        }

        OnEditLogged?.Invoke(entry);
    }

    private float[] ConvertPosition(Vector3 unityPos)
    {
        switch (coordinateMode)
        {
            case CoordinateExportMode.ConvertToRevit:
                // Unity Y-up to Revit Z-up
                // Unity (X, Y, Z) -> Revit (X, -Z, Y)
                return new float[] { unityPos.x, -unityPos.z, unityPos.y };

            case CoordinateExportMode.UnityNative:
            default:
                return new float[] { unityPos.x, unityPos.y, unityPos.z };
        }
    }

    private GameObject FindObjectByName(string name)
    {
        // Try to find by ElementIdentifier first
        ElementIdentifier[] identifiers = FindObjectsOfType<ElementIdentifier>();
        foreach (var id in identifiers)
        {
            if (id.Matches(name))
            {
                return id.gameObject;
            }
        }

        // Fallback to GameObject.Find
        return GameObject.Find(name);
    }

    /// <summary>
    /// Undoes the last edit, moving the object back to its previous position.
    /// </summary>
    public bool Undo()
    {
        if (undoStack.Count == 0)
        {
            Debug.Log("[EditLogger] Nothing to undo");
            return false;
        }

        UndoAction undo = undoStack.Pop();

        if (undo.targetObject != null)
        {
            undo.targetObject.transform.position = undo.previousPosition;
            Debug.Log($"[EditLogger] Undid move on {undo.targetObject.name}");

            // Remove the edit from the log
            if (undo.editIndex >= 0 && undo.editIndex < editLog.edits.Count)
            {
                editLog.edits.RemoveAt(undo.editIndex);
                SaveEditLog();
            }

            OnEditUndone?.Invoke();
            return true;
        }

        Debug.LogWarning("[EditLogger] Undo target no longer exists");
        return false;
    }

    /// <summary>
    /// Gets whether undo is available.
    /// </summary>
    public bool CanUndo => undoStack.Count > 0;

    private void SaveEditLog()
    {
        try
        {
            string json = JsonUtility.ToJson(editLog, true);
            File.WriteAllText(FilePath, json);

            if (logToConsole)
            {
                Debug.Log($"[EditLogger] Saved {editLog.edits.Count} edits to {FilePath}");
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"[EditLogger] Failed to save edit log: {e.Message}");
        }
    }

    /// <summary>
    /// Clears all logged edits.
    /// </summary>
    public void ClearEdits()
    {
        editLog.edits.Clear();
        undoStack.Clear();
        SaveEditLog();
        Debug.Log("[EditLogger] Cleared all edits");
    }

    /// <summary>
    /// Gets the current edit count.
    /// </summary>
    public int EditCount => editLog?.edits?.Count ?? 0;

    /// <summary>
    /// Gets the file path where edits are saved.
    /// </summary>
    public string GetFilePath()
    {
        return FilePath;
    }

    /// <summary>
    /// Gets a copy of all edits.
    /// </summary>
    public List<EditEntry> GetAllEdits()
    {
        return new List<EditEntry>(editLog.edits);
    }

    private void TrimUndoStackIfNeeded()
    {
        if (maxUndoSteps <= 0 || undoStack.Count <= maxUndoSteps)
        {
            return;
        }

        // Stack.ToArray returns items from top (most recent) to bottom (oldest).
        // Keep the most recent maxUndoSteps items and rebuild the stack.
        UndoAction[] items = undoStack.ToArray();
        int keepCount = Math.Min(maxUndoSteps, items.Length);

        undoStack.Clear();
        for (int i = keepCount - 1; i >= 0; i--)
        {
            undoStack.Push(items[i]);
        }
    }
}

/// <summary>
/// Stores undo information for a single edit.
/// </summary>
public class UndoAction
{
    public GameObject targetObject;
    public Vector3 previousPosition;
    public int editIndex;
}

/// <summary>
/// Root object for the edit log JSON file.
/// </summary>
[Serializable]
public class EditLogFile
{
    public List<EditEntry> edits = new List<EditEntry>();
}

/// <summary>
/// Represents a single edit entry (element movement).
/// </summary>
[Serializable]
public class EditEntry
{
    public string element_name;
    public float[] original_position;
    public float[] new_position;
    public string timestamp;
}
