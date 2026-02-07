# Visualyze Core-Loop MVP - Implementation Plan

## Overview
Build a bidirectional VR-to-Revit prototype:
1. Load Revit model (glTF) in Quest VR
2. Grab and move a duct with hand tracking
3. Log move to JSON
4. Revit plugin reads JSON and applies the move

## Environment Summary
- **Mac (primary)**: Unity 2022 LTS development, Quest builds
- **Windows PC (secondary)**: Revit 2025 + Visual Studio for plugin development
- **Quest**: Developer mode needs setup, sideload via USB/adb
- **File transfer**: Manual copy of JSON via adb pull

---

## Phase 1: Environment Setup

### 1.1 Mac - Unity Setup
1. Download Unity Hub from https://unity.com/download
2. Install Unity 2022.3 LTS (latest patch) with modules:
   - Android Build Support
   - Android SDK & NDK Tools
   - OpenJDK
3. Create new 3D project: `visualyze-core-loop-mvp/vr-client`

### 1.2 Mac - Meta XR SDK Setup
1. In Unity Package Manager, add packages:
   - Meta XR All-in-One SDK (from Asset Store or .unitypackage)
   - GLTFast (for runtime glTF loading): `com.unity.cloud.gltfast`
2. Configure Project Settings:
   - Switch platform to Android
   - Set texture compression to ASTC
   - Enable OpenXR or Oculus XR Plugin
   - Set minimum API level to Android 10 (API 29)

### 1.3 Quest Developer Mode
1. Create Meta developer account at https://developer.oculus.com
2. Create an "organization" (any name)
3. On phone: Open Meta app → Devices → Select Quest → Developer Mode → Enable
4. On Mac: Install Android platform-tools for adb
   ```
   brew install android-platform-tools
   ```
5. Connect Quest via USB, allow debugging when prompted

### 1.4 Windows PC - Revit & Visual Studio Setup
1. Download and install Visual Studio 2022 Community
   - Workloads: ".NET desktop development"
2. Download Revit 2025 (student license from Autodesk Education)
   - https://www.autodesk.com/education/edu-software
3. Install Revit 2025
4. Locate Revit API DLLs (needed for plugin):
   - `C:\Program Files\Autodesk\Revit 2025\RevitAPI.dll`
   - `C:\Program Files\Autodesk\Revit 2025\RevitAPIUI.dll`

### 1.5 glTF Export from Revit
**Recommended: SimLab glTF Exporter** (free trial, simple)
- Download from https://www.simlab-soft.com/3d-plugins/gltf-exporter-for-revit.aspx
- Alternative: Tridify (free, more complex)
- Alternative: Export to FBX from Revit, convert to glTF using Blender

---

## Phase 2: Project Structure

```
visualyze-core-loop-mvp/
├── README.md
├── IMPLEMENTATION-PLAN.md              # This plan
├── vr-client/                          # Unity project
│   └── Assets/
│       ├── Scenes/
│       │   └── VisualyzeMVP.unity
│       ├── Scripts/
│       │   ├── HandGrabber.cs
│       │   ├── EditLogger.cs
│       │   └── ModelLoader.cs
│       ├── Materials/
│       │   └── SelectedMaterial.mat
│       ├── Models/
│       │   └── (glTF files go here)
│       ├── Prefabs/
│       └── StreamingAssets/
│           └── duct_model.gltf
├── revit-plugin/
│   ├── VisualyzePlugin.sln
│   ├── VisualyzePlugin.csproj
│   ├── VisualyzePlugin.addin
│   ├── EditLog.cs
│   └── RevitEditApplier.cs
├── test-data/
│   └── sample-edits.json
└── docs/
    ├── setup-guide.md
    ├── troubleshooting.md
    └── demo-script.md
```

---

## Phase 3: Unity VR Client Implementation

### 3.1 Scene Setup (VisualyzeMVP.unity)
1. Create new scene
2. Add OVRCameraRig (from Meta XR SDK)
3. Configure hand tracking:
   - Add OVRHand components to LeftHandAnchor and RightHandAnchor
   - Enable hand tracking in OVRManager
4. Add empty GameObject "ModelRoot" at origin
5. Add directional light
6. Set scene scale (1 Unity unit = 1 meter)

### 3.2 ModelLoader.cs
- Uses GLTFast to load glTF from StreamingAssets
- Finds child object named "Duct" or similar
- Adds tag "Interactable" and a BoxCollider
- Parents to ModelRoot

### 3.3 HandGrabber.cs
- Attached to each hand (LeftHand, RightHand)
- Uses OVRHand.GetFingerIsPinching(OVRHand.HandFinger.Index)
- On pinch start: raycast or proximity check for Interactable
- Grab: parent object to hand, store original position
- On pinch end: unparent, notify EditLogger

### 3.4 EditLogger.cs
- Singleton pattern
- Maintains list of edits
- Writes to Application.persistentDataPath on each edit

JSON format:
```json
{
  "edits": [
    {
      "element_name": "Duct_01",
      "original_position": [0.0, 1.5, 0.0],
      "new_position": [0.5, 1.5, 0.0],
      "timestamp": "2025-01-31T10:30:00Z"
    }
  ]
}
```

### 3.5 Materials
- Create `SelectedMaterial.mat`: bright green, emission enabled
- Default material: gray/white standard

---

## Phase 4: Revit Plugin Implementation

### 4.1 Project Setup (Windows)
1. Create new Class Library project (.NET Framework 4.8)
2. Name: `VisualyzePlugin`
3. Add references:
   - `RevitAPI.dll`
   - `RevitAPIUI.dll`

### 4.2 VisualyzePlugin.addin
Manifest file for Revit to discover the plugin.

### 4.3 EditLog.cs
POCO classes for JSON deserialization.

### 4.4 RevitEditApplier.cs
IExternalCommand implementation:
1. Read JSON from hardcoded path (`C:\VisualyzeEdits\visualyze_edits.json`)
2. Parse each edit entry
3. Find element by name using FilteredElementCollector
4. Calculate movement vector (new - original)
5. Convert units: Unity meters → Revit feet (× 3.28084)
6. Use ElementTransformUtils.MoveElement()
7. Show TaskDialog with results

### 4.5 Build & Deploy
1. Build project → produces `VisualyzePlugin.dll`
2. Copy to: `C:\ProgramData\Autodesk\Revit\Addins\2025\`
3. Copy `.addin` manifest to same folder
4. Restart Revit
5. Find command in Add-Ins tab → External Tools

---

## Phase 5: Test Data & Integration

### 5.1 Sample Revit Model
- 2 walls forming an L-shape
- 1 horizontal duct segment named "Duct_01"
- Export to glTF
- Place in Unity: `Assets/StreamingAssets/duct_model.gltf`

### 5.2 End-to-End Test Flow
1. **Revit**: Create model, export to glTF
2. **Unity**: Place glTF in StreamingAssets, build APK
3. **Quest**: Install APK via `adb install`
4. **Quest**: Run app, grab duct, move it, release
5. **Mac**: Pull JSON: `adb pull /sdcard/Android/data/com.visualyze.mvp/files/visualyze_edits.json ./`
6. **Windows**: Copy JSON to `C:\VisualyzeEdits\`
7. **Revit**: Open model, run "Visualyze Apply Edits" command
8. **Verify**: Duct moved in Revit model

---

## Verification Checklist

- [ ] Unity project compiles without errors
- [ ] APK builds successfully for Android
- [ ] glTF loads in Unity Editor (play mode)
- [ ] Hand tracking works in Quest
- [ ] Grab/move interaction functions
- [ ] JSON file is created with correct format
- [ ] Revit plugin compiles
- [ ] Plugin appears in Revit Add-Ins tab
- [ ] Plugin reads JSON and moves element
- [ ] Full loop demonstrated end-to-end
