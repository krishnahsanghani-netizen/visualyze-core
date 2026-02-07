# Skeleton V1 - File Structure

```
visualyze-core-loop-mvp/
├── README.md                          # Quickstart, how to build/test
├── vr-client/                         # Unity project (Quest app)
│   ├── Packages/                      # Unity packages (auto-generated)
│   ├── Assets/
│   │   ├── Scenes/
│   │   │   └── VisualyzeMVP.unity     # Main VR scene
│   │   ├── Scripts/
│   │   │   ├── HandGrabber.cs         # Hand pinch detection + grab logic
│   │   │   ├── EditLogger.cs          # Records position changes to JSON
│   │   │   └── ModelLoader.cs         # Loads glTF Revit model
│   │   ├── Materials/
│   │   │   └── SelectedMaterial.mat   # Green highlight when grabbed
│   │   └── Prefabs/
│   │       └── RevitModel.prefab      # Imported glTF (duct + walls)
│   ├── ProjectSettings/
│   └── Builds/
│       └── visualyze-mvp.apk          # Final Quest build
├── revit-plugin/                      # Revit add-in manifest
│   ├── EditModels/
│   │   ├── EditLog.cs                 # JSON schema (element name + positions)
│   │   └── RevitEditApplier.cs        # ExternalCommand: read JSON, move elements
│   └── bin/Debug/
│       └── VisualyzePlugin.dll        # Compiled plugin
├── test-data/                         # Shared assets for testing
│   ├── original-revit-model.rvt       # Simple model: 2 walls + 1 duct
│   ├── duct_01.gltf                   # Exported glTF for VR
│   └── sample-edits.json              # Example JSON output from VR
└── docs/
    ├── setup-guide.md                 # How to get Revit Student license
    ├── troubleshooting.md             # Common errors + fixes
    └── architect-demo-script.md       # 15-min demo script for validation
```
