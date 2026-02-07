# Skeleton V2 - Implementation Spec

Create the complete file/folder structure above for Visualyze core-loop MVP.

**VR side (Unity):**
- HandGrabber.cs: Detect pinch on collider, grab object, parent to hand, unparent on release
- EditLogger.cs: On ungrab, calculate delta, append to JSON in Application.persistentDataPath
- ModelLoader.cs: Load hardcoded glTF at startup, tag one object "Duct_01" as interactable

**Revit side (C#):**
- RevitEditApplier.cs: IExternalCommand that reads JSON from hardcoded path, finds element by name, uses ElementTransformUtils.MoveElement
- EditLog.cs: Simple POCO for JSON (string elementName, Vector3 originalPos, Vector3 newPos)

**Make it work end-to-end:**
1. Hardcode all paths for simplicity
2. Use simple test model (2 walls + 1 duct)
3. Output JSON: {"edits": [{"element_name": "Duct_01", "original_position": [0,0,0], "new_position": [1,0,0]}]}
4. Revit plugin moves element by vector difference

**Include:**
- README with exact build steps
- Sample Revit model (describe it)
- Troubleshooting for common errors (glTF import, hand tracking, Revit API)

Generate ALL files with working code. Keep it simple but functional.
