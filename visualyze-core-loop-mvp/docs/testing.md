# Testing Guide

This project uses manual smoke tests. There are no automated tests yet.

## Scope

Manual checks cover:
- VR client model loading and hand grab
- JSON edit log creation
- Revit plugin applying edits
- End-to-end data transfer

## Prerequisites

- Unity 2022.3 LTS with Meta XR SDK and GLTFast installed
- Quest in developer mode and visible in `adb devices`
- Revit 2025 with the Visualyze plugin installed
- A glTF model named `duct_model.gltf` in `vr-client/Assets/StreamingAssets/`

## VR Client Smoke Test

Steps:
1. Open `vr-client/` in Unity.
2. Enter Play Mode in the Editor.
3. Confirm a model loads or the test primitives appear.
4. Pinch and grab a target element.
5. Move the element and release.

Expected:
- No console errors.
- Grabbed element highlights.
- A new edit is logged.

## JSON Log Smoke Test

Steps:
1. Build and deploy the APK to Quest.
2. Run the app and move one element.
3. Pull the log file:
   `adb pull /sdcard/Android/data/com.visualyze.mvp/files/visualyze_edits.json ./`
4. Open the JSON file and verify structure.

Expected:
- File exists and parses as JSON.
- At least one entry in `edits` with positions and timestamp.

## Revit Plugin Smoke Test (Local JSON)

Steps:
1. Copy `test-data/sample-edits.json` to `C:\VisualyzeEdits\visualyze_edits.json`.
2. Open Revit and the matching model.
3. Run **Add-Ins → External Tools → Visualyze Apply Edits**.

Expected:
- Confirmation dialog appears.
- One or more elements move.
- Result dialog reports moved elements and any failures.

## End-to-End Smoke Test

Steps:
1. Export the Revit model to glTF.
2. Load the model in Quest and move an element.
3. Pull the JSON log with adb.
4. Copy the JSON to `C:\VisualyzeEdits\visualyze_edits.json`.
5. Run the Revit plugin.

Expected:
- Element moves in Revit to the expected location.

## Known Gaps

- No automated tests for Unity scripts.
- No automated tests for the Revit plugin.
- Manual model export and file transfer are required.
