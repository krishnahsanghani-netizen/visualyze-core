# Visualyze MVP Setup Guide

Complete setup instructions for all platforms.

## Table of Contents
1. [Mac - Unity Setup](#mac---unity-setup)
2. [Mac - Meta XR SDK Setup](#mac---meta-xr-sdk-setup)
3. [Quest Developer Mode](#quest-developer-mode)
4. [Windows - Revit & Visual Studio Setup](#windows---revit--visual-studio-setup)
5. [glTF Export from Revit](#gltf-export-from-revit)

---

## Mac - Unity Setup

### 1. Install Unity Hub
1. Download Unity Hub from https://unity.com/download
2. Install and launch Unity Hub
3. Sign in or create a Unity account

### 2. Install Unity 2022.3 LTS
1. In Unity Hub, go to **Installs** → **Install Editor**
2. Select **Unity 2022.3 LTS** (latest patch version)
3. Click **Next** and select these modules:
   - ✅ Android Build Support
   - ✅ Android SDK & NDK Tools
   - ✅ OpenJDK
4. Click **Install** and wait for completion

### 3. Create the Project
1. In Unity Hub, go to **Projects** → **New Project**
2. Select **3D** template
3. Name: `vr-client`
4. Location: `visualyze-core-loop-mvp/`
5. Click **Create Project**

---

## Mac - Meta XR SDK Setup

### 1. Import Meta XR All-in-One SDK
Option A - Unity Asset Store:
1. Open https://assetstore.unity.com/packages/tools/integration/meta-xr-all-in-one-sdk-269657
2. Click **Add to My Assets**
3. In Unity: **Window** → **Package Manager**
4. Select **My Assets** dropdown
5. Find and import **Meta XR All-in-One SDK**

Option B - Direct Download:
1. Download from https://developer.oculus.com/downloads/unity/
2. In Unity: **Assets** → **Import Package** → **Custom Package**
3. Select the downloaded .unitypackage

### 2. Import GLTFast
1. **Window** → **Package Manager**
2. Click **+** → **Add package by name**
3. Enter: `com.unity.cloud.gltfast`
4. Click **Add**

### 3. Configure Project Settings

#### Switch to Android Platform
1. **File** → **Build Settings**
2. Select **Android**
3. Click **Switch Platform**

#### Player Settings
1. **Edit** → **Project Settings** → **Player**
2. Under **Android** tab:
   - Company Name: `Visualyze`
   - Product Name: `Visualyze MVP`
   - Package Name: `com.visualyze.mvp`
   - Minimum API Level: **Android 10.0 (API level 29)**

#### XR Plugin Management
1. **Edit** → **Project Settings** → **XR Plug-in Management**
2. Click **Install XR Plugin Management** if needed
3. Under **Android** tab:
   - ✅ Enable **Oculus** (or **OpenXR**)

#### Texture Compression
1. **Edit** → **Project Settings** → **Player** → **Android**
2. Under **Other Settings** → **Rendering**:
   - Texture Compression: **ASTC**

### 4. Configure OVRManager
1. In your scene, add an empty GameObject named "XR Setup"
2. Add **OVRManager** component
3. Settings:
   - Tracking Origin Type: **Floor Level**
   - Hand Tracking Support: **Controllers And Hands**
   - Hand Tracking Frequency: **MAX**

---

## Quest Developer Mode

### 1. Create Meta Developer Account
1. Go to https://developer.oculus.com
2. Click **Sign Up** or log in with your Meta account
3. Complete the developer registration

### 2. Create an Organization
1. Go to https://developer.oculus.com/manage/organizations/
2. Click **Create Organization**
3. Enter any name (e.g., "Visualyze Development")
4. Accept terms and create

### 3. Enable Developer Mode on Quest
1. On your phone, open the **Meta Quest** app
2. Go to **Devices** → Select your Quest headset
3. Tap **Headset Settings** → **Developer Mode**
4. Toggle **Developer Mode** ON
5. Restart your Quest headset

### 4. Install ADB on Mac
```bash
brew install android-platform-tools
```

### 5. Connect Quest to Mac
1. Connect Quest to Mac with USB-C cable
2. Put on the Quest headset
3. A popup will ask "Allow USB debugging?" → Click **Allow**
4. Verify connection:
```bash
adb devices
```
You should see your Quest listed.

---

## Windows - Revit & Visual Studio Setup

### 1. Install Visual Studio 2022 Community
1. Download from https://visualstudio.microsoft.com/downloads/
2. Run the installer
3. Select workloads:
   - ✅ **.NET desktop development**
4. Click **Install**

### 2. Get Revit 2025 (Student License)
1. Go to https://www.autodesk.com/education/edu-software
2. Create an Autodesk account with your .edu email
3. Search for "Revit"
4. Download Revit 2025
5. Install with default settings

### 3. Locate Revit API DLLs
After installation, verify these files exist:
- `C:\Program Files\Autodesk\Revit 2025\RevitAPI.dll`
- `C:\Program Files\Autodesk\Revit 2025\RevitAPIUI.dll`

### 4. Build the Plugin
1. Open `revit-plugin/VisualyzePlugin.sln` in Visual Studio
2. Right-click solution → **Restore NuGet Packages**
3. Build → **Build Solution** (or Ctrl+Shift+B)
4. Find output in `revit-plugin/bin/Debug/`

### 5. Deploy the Plugin
Copy these files to `C:\ProgramData\Autodesk\Revit\Addins\2025\`:
- `VisualyzePlugin.dll`
- `VisualyzePlugin.addin`

### 6. Verify Installation
1. Start Revit 2025
2. Open or create a project
3. Go to **Add-Ins** tab → **External Tools**
4. You should see "Visualyze Apply Edits"

---

## glTF Export from Revit

### Recommended: SimLab glTF Exporter

1. Download from https://www.simlab-soft.com/3d-plugins/gltf-exporter-for-revit.aspx
2. Install the plugin
3. Restart Revit
4. In Revit: **Add-Ins** → **SimLab** → **glTF Exporter**
5. Configure settings:
   - Format: **glTF** (not GLB for easier debugging)
   - Scale: **Meters** (to match Unity)
   - Include: Geometry only (no lights/cameras)
6. Export your model

### Alternative: Blender Conversion

If SimLab doesn't work:
1. In Revit: **File** → **Export** → **FBX**
2. Open Blender
3. **File** → **Import** → **FBX**
4. **File** → **Export** → **glTF 2.0**
5. Settings:
   - Format: glTF Separate
   - Apply Modifiers: Yes

### Place in Unity

Copy the exported `.gltf` file to:
```
vr-client/Assets/StreamingAssets/duct_model.gltf
```

If there are separate .bin or texture files, copy those too.
Model assets are not included in this repo, so provide your own export.

---

## Verification Checklist

After completing setup, verify:

- [ ] Unity opens the vr-client project without errors
- [ ] Meta XR SDK imported successfully
- [ ] GLTFast package visible in Package Manager
- [ ] Android build target selected
- [ ] Quest appears in `adb devices` output
- [ ] Visual Studio builds the Revit plugin
- [ ] Plugin appears in Revit Add-Ins tab
- [ ] glTF file exported from Revit loads in Unity

---

## Next Steps

Once setup is complete:
1. Create the Unity scene (see main documentation)
2. Create a sample Revit model with a duct
3. Export to glTF and test loading in Unity
4. Build and deploy to Quest
5. Test the full workflow
