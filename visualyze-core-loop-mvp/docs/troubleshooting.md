# Troubleshooting Guide

Common issues and solutions for the Visualyze MVP.

## Table of Contents
1. [Unity / VR Client Issues](#unity--vr-client-issues)
2. [glTF Import Issues](#gltf-import-issues)
3. [Hand Tracking Issues](#hand-tracking-issues)
4. [Quest / ADB Issues](#quest--adb-issues)
5. [Revit Plugin Issues](#revit-plugin-issues)
6. [JSON / Data Transfer Issues](#json--data-transfer-issues)

---

## Unity / VR Client Issues

### Build fails with Android errors

**Symptom**: Build fails with "Android SDK not found" or similar.

**Solution**:
1. **Edit** → **Preferences** → **External Tools**
2. Verify Android SDK and NDK paths are set
3. If missing, reinstall Unity with Android modules:
   - Unity Hub → Installs → Click gear on Unity 2022.3 → Add Modules

### Meta XR SDK import errors

**Symptom**: Errors after importing Meta XR SDK.

**Solution**:
1. Close Unity
2. Delete `Library/` folder in project
3. Reopen Unity (will rebuild)
4. Re-import Meta XR SDK

### OVRHand not found

**Symptom**: `The type or namespace name 'OVRHand' could not be found`

**Solution**:
1. Ensure Meta XR Core SDK is imported
2. Check that Oculus Integration is not conflicting
3. Add `using Oculus.Interaction;` if using newer SDK versions

### Compiler errors in scripts

**Symptom**: Scripts show errors about missing types.

**Solution**:
1. Verify GLTFast is installed: Package Manager → search `gltfast`
2. Verify Meta XR SDK is imported correctly
3. Check Unity console for specific missing references

---

## glTF Import Issues

### Model doesn't load

**Symptom**: No model appears, console shows load errors.

**Solutions**:
1. Check file path is correct: `Application.streamingAssetsPath + "/duct_model.gltf"`
2. Ensure StreamingAssets folder exists: `Assets/StreamingAssets/`
3. Check console for GLTFast specific errors
4. Try loading in glTF Viewer (https://gltf-viewer.donmccurdy.com/) to verify file

### Model is tiny or huge

**Symptom**: Model appears but at wrong scale.

**Solution**:
1. Check Revit export units (should be meters for Unity)
2. In SimLab exporter, verify Scale setting
3. Adjust scale in Unity:
   ```csharp
   modelRoot.localScale = Vector3.one * 0.01f; // or appropriate factor
   ```

### Model has no materials / is pink

**Symptom**: Model appears but textures are missing or pink.

**Solutions**:
1. Ensure texture files are included with glTF
2. For GLB format, textures are embedded
3. Check Revit export settings include materials
4. Assign a default material in Unity if textures not needed for MVP

### Model faces wrong direction

**Symptom**: Model is rotated incorrectly.

**Solution**:
1. Unity uses Y-up, Revit uses Z-up
2. Add rotation to ModelRoot:
   ```csharp
   modelRoot.rotation = Quaternion.Euler(-90, 0, 0);
   ```

### Can't find duct in loaded model

**Symptom**: Model loads but duct isn't found for interaction.

**Solutions**:
1. Check actual object names in Unity hierarchy after load
2. Adjust `ductSearchName` in ModelLoader inspector
3. Set element name explicitly in Revit before export
4. Use fallback logic that tags first mesh found

---

## Hand Tracking Issues

### Hands not visible

**Symptom**: Hand tracking enabled but no hands appear.

**Solutions**:
1. Ensure good lighting (Quest needs to see your hands)
2. Check OVRManager settings:
   - Hand Tracking Support: Controllers And Hands
   - Hand Tracking Frequency: MAX
3. Verify Quest system hand tracking is enabled:
   - Settings → Movement Tracking → Hand Tracking

### Pinch not detected

**Symptom**: Pinching doesn't trigger grab.

**Solutions**:
1. Check OVRHand component is attached to hand anchors
2. Verify `ovrHand.IsTracked` returns true
3. Adjust pinch detection:
   ```csharp
   // Try using pinch strength instead of bool
   float pinchStrength = ovrHand.GetFingerPinchStrength(OVRHand.HandFinger.Index);
   bool isPinching = pinchStrength > 0.7f;
   ```

### Can't grab objects

**Symptom**: Pinch works but objects don't grab.

**Solutions**:
1. Ensure objects have Collider components
2. Check tag is set to "Interactable" OR has InteractableElement component
3. Increase grab radius in HandGrabber
4. Verify layer mask includes object's layer
5. Add debug logging to check what's being detected

### Objects jitter when grabbed

**Symptom**: Grabbed objects shake or are unstable.

**Solutions**:
1. Ensure Rigidbody.isKinematic = true
2. Disable physics interpolation
3. Use LateUpdate for position updates if needed

---

## Quest / ADB Issues

### Quest not detected

**Symptom**: `adb devices` shows empty list.

**Solutions**:
1. Try different USB cable (use data cable, not charge-only)
2. Try different USB port
3. In Quest: Settings → Developer → USB Connection Mode → File Transfer
4. Restart ADB:
   ```bash
   adb kill-server
   adb start-server
   adb devices
   ```

### "Unauthorized" in adb devices

**Symptom**: Quest shows but says "unauthorized".

**Solution**:
1. Put on Quest headset
2. Look for "Allow USB debugging" popup
3. Check "Always allow from this computer"
4. Click "Allow"

### App install fails

**Symptom**: `adb install` gives error.

**Solutions**:
1. Uninstall previous version: `adb uninstall com.visualyze.mvp`
2. Check APK path is correct
3. Ensure enough storage on Quest
4. Try: `adb install -r path/to/app.apk` (replace existing)

### Can't find JSON file on Quest

**Symptom**: `adb pull` fails or file not found.

**Solution**:
1. Correct path format:
   ```bash
   adb pull /sdcard/Android/data/com.visualyze.mvp/files/visualyze_edits.json ./
   ```
2. Check package name matches: `com.visualyze.mvp`
3. Run app and make at least one edit first
4. List directory to verify:
   ```bash
   adb shell ls /sdcard/Android/data/com.visualyze.mvp/files/
   ```

---

## Revit Plugin Issues

### Plugin not appearing in Revit

**Symptom**: "Visualyze Apply Edits" not in Add-Ins tab.

**Solutions**:
1. Verify files copied to correct location:
   - `C:\ProgramData\Autodesk\Revit\Addins\2025\VisualyzePlugin.dll`
   - `C:\ProgramData\Autodesk\Revit\Addins\2025\VisualyzePlugin.addin`
2. ProgramData is hidden - use address bar to navigate
3. Restart Revit completely
4. Check Revit version matches (2025)

### Build errors in Visual Studio

**Symptom**: Project won't compile.

**Solutions**:
1. Verify Revit API DLL paths in .csproj match your installation
2. Install missing packages: right-click solution → Restore NuGet Packages
3. Ensure .NET Framework 4.8 is installed
4. Check RevitAPI.dll exists at specified path

### "Could not load file or assembly"

**Symptom**: Plugin loads but crashes with assembly error.

**Solutions**:
1. Don't copy RevitAPI.dll to addins folder (it's already loaded by Revit)
2. Ensure .csproj has `<Private>False</Private>` for Revit references
3. Check all required DLLs are in same folder as plugin

### Element not found

**Symptom**: Plugin runs but says "Element not found: Duct_01"

**Solutions**:
1. Check element naming in Revit matches VR log
2. Element may have different internal name
3. Try using Mark parameter in Revit
4. Modify FindElementByName to search more broadly
5. Use Element ID instead of name (requires modifying VR app)

### Movement is wrong direction/magnitude

**Symptom**: Element moves but incorrectly.

**Solutions**:
1. Check coordinate system conversion (Y-up vs Z-up)
2. Verify unit conversion (meters to feet: × 3.28084)
3. Check Revit export settings match assumed orientation
4. Add debug output to see calculated movement values

### Transaction error

**Symptom**: "Changing document is not permitted in read-only mode"

**Solution**:
1. Ensure transaction is started before modifications:
   ```csharp
   using (Transaction trans = new Transaction(doc, "name"))
   {
       trans.Start();
       // ... modifications ...
       trans.Commit();
   }
   ```

---

## JSON / Data Transfer Issues

### JSON file empty or corrupted

**Symptom**: JSON file exists but is empty or has errors.

**Solutions**:
1. Check write permissions on Quest
2. Verify EditLogger is attached to a GameObject in scene
3. Look for errors in Unity console during save
4. Manually inspect JSON for syntax errors

### JSON parsing fails

**Symptom**: Revit plugin can't read the JSON.

**Solutions**:
1. Validate JSON at https://jsonlint.com/
2. Check encoding is UTF-8
3. Ensure property names match exactly (case sensitive for some parsers)
4. Check for trailing commas (not valid in JSON)

### Edits apply to wrong element

**Symptom**: Wrong element moves in Revit.

**Solutions**:
1. Use unique, specific names for elements
2. Consider using Element IDs instead of names
3. Add logging to see which element was matched
4. Filter by category more precisely

---

## Still Having Issues?

1. Check Unity Console for error messages
2. Check Revit journal file: `%LOCALAPPDATA%\Autodesk\Revit\Autodesk Revit 2025\Journals`
3. Add Debug.Log statements to trace execution
4. Test each component in isolation
5. Verify end-to-end with sample-edits.json test file first
