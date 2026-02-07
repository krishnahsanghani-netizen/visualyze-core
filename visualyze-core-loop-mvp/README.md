# Visualyze Core-Loop MVP

Prototype demonstrating a simple, reliable VR-to-Revit edit loop:
1. Load a Revit-exported glTF model in Quest VR
2. Grab and move a building element with hand tracking
3. Log movements to JSON
4. Revit plugin reads JSON and applies the changes

This repo is designed to be a clean, repeatable demo of the pipeline rather than a production system.

## Prerequisites

### Mac (Primary Development)
- Unity Hub with Unity 2022.3 LTS
- Android Build Support, SDK, NDK, OpenJDK modules
- `brew install android-platform-tools` for adb

### Windows PC (Revit Development)
- Visual Studio 2022 Community
- Revit 2025 (student license available)
- .NET Framework 4.8

### Quest
- Developer mode enabled
- USB debugging allowed

## Project Structure

```
visualyze-core-loop-mvp/
├── vr-client/                    # Unity project
│   └── Assets/
│       ├── Scenes/               # Unity scenes
│       ├── Scripts/              # C# scripts
│       ├── Materials/            # Materials for visual feedback
│       ├── Models/               # glTF models
│       └── Prefabs/              # Reusable prefabs
├── revit-plugin/                 # Revit 2025 plugin
├── test-data/                    # Sample JSON for testing
└── docs/                         # Documentation
```

## Quick Start

### VR Client (Mac)
1. Open `vr-client/` in Unity 2022.3 LTS
2. Install Meta XR All-in-One SDK and GLTFast packages
3. Place your glTF model in `Assets/StreamingAssets/duct_model.gltf`
4. Build for Android (Quest)
5. Install: `adb install path/to/build.apk`

Note: Model assets are not included in this repo. Provide your own glTF export.

### Revit Plugin (Windows)
1. Open `revit-plugin/VisualyzePlugin.sln` in Visual Studio
2. Build the solution
3. Copy `VisualyzePlugin.dll` and `VisualyzePlugin.addin` to:
   `C:\ProgramData\Autodesk\Revit\Addins\2025\`
4. Restart Revit
5. Find "Visualyze Apply Edits" in Add-Ins → External Tools

### End-to-End Workflow
1. Create model in Revit, export to glTF
2. Build and deploy VR app to Quest
3. In VR: grab duct, move it, release
4. Pull JSON: `adb pull /sdcard/Android/data/com.visualyze.mvp/files/visualyze_edits.json ./`
5. Copy JSON to `C:\VisualyzeEdits\` on Windows
6. In Revit: run "Visualyze Apply Edits"
7. Verify the duct moved

## Testing

This project uses manual smoke tests (Unity + Revit). See `docs/testing.md` for step-by-step checklists and expected results.

## Known Limitations

- Single hardcoded model path
- Manual JSON file transfer (no network sync)
- Element matching by name only
- No conflict resolution for multiple edits
- VR scale must match Revit export scale

## Documentation

- [Setup Guide](docs/setup-guide.md) - Detailed installation instructions
- [Troubleshooting](docs/troubleshooting.md) - Common issues and solutions
- [Demo Script](docs/demo-script.md) - Walkthrough for demonstrations
- [Testing Guide](docs/testing.md) - Manual test plan and checklists
- [Architecture Overview](docs/architecture.md) - Components and data flow

## License

All rights reserved. See `LICENSE`.
