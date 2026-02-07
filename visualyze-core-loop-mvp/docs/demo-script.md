# Demo Script

A walkthrough for demonstrating the Visualyze MVP.

## Overview

**Duration**: ~15 minutes

**Goal**: Show bidirectional VR-to-Revit workflow

**Setup Required**:
- Quest headset with app installed
- Mac with adb connected to Quest
- Windows PC with Revit open (same model)
- Both computers on same network or manual file transfer ready

---

## Pre-Demo Checklist

### Equipment
- [ ] Quest headset charged (>50%)
- [ ] USB cable for Quest → Mac connection
- [ ] Mac and Windows PC ready
- [ ] Backup Quest available (if possible)

### Software State
- [ ] VR app installed on Quest: `adb devices` shows device
- [ ] Revit 2025 open with sample model
- [ ] Revit plugin installed and verified
- [ ] JSON folder exists: `C:\VisualyzeEdits\`
- [ ] Clear any old JSON files

### Environment
- [ ] Good lighting for hand tracking
- [ ] Clear space for VR demo
- [ ] Screen sharing ready for audience

---

## Demo Flow

### Part 1: Introduction (2 min)

**Say**: "Today I'll demonstrate our VR-to-Revit synchronization prototype. We're solving the problem of making BIM model edits in an immersive environment and having those changes flow back to the source model."

**Show**:
1. Revit model on Windows PC (share screen)
2. Point out the duct element we'll be moving

### Part 2: VR Experience (5 min)

**Say**: "Let me put on the headset and show you the VR experience."

**Do**:
1. Put on Quest headset
2. Launch Visualyze MVP app
3. Wait for model to load

**Say** (while in VR, if mirroring Quest to Mac):
"You can see the same model we had in Revit, loaded from a glTF export."

**Do**:
1. Extend hands, show hand tracking
2. Approach the duct element
3. "I'll pinch to grab this duct..."
4. Grab the duct (it turns green)
5. Move it visibly (e.g., 1 meter to the right)
6. "And release to set its new position"
7. Release the duct

**Say**: "That movement was just logged to a JSON file on the headset."

### Part 3: Data Transfer (3 min)

**Do**:
1. Remove headset
2. On Mac terminal:
   ```bash
   adb pull /sdcard/Android/data/com.visualyze.mvp/files/visualyze_edits.json ./
   ```

**Say**: "I'm pulling the edit log from the Quest to my Mac."

**Show**:
1. Open the JSON file
2. Point out the element name, original position, new position
3. "You can see the exact movement vector recorded"

**Do** (transfer to Windows):
1. Copy file to Windows (network share, USB, or email)
2. Place in `C:\VisualyzeEdits\`

### Part 4: Revit Integration (4 min)

**Say**: "Now let's apply this change back to Revit."

**Do** (on Windows PC, screen shared):
1. In Revit, go to **Add-Ins** → **External Tools**
2. Click **Visualyze Apply Edits**
3. Wait for dialog showing success

**Show**:
1. The duct has moved in the Revit model
2. Zoom in/orbit to clearly show the new position
3. "The movement from VR has been applied to the source BIM model"

### Part 5: Wrap Up (1 min)

**Say**:
"This demonstrates the core loop: view in VR, make spatial edits with your hands, and synchronize back to Revit.

What we've shown today is the foundation. From here we can add:
- Real-time synchronization
- Multi-user collaboration
- More complex edit types
- Clash detection in VR

Questions?"

---

## Fallback Plans

### If Hand Tracking Doesn't Work

**Backup**: Use controllers instead
- Pre-configure app with controller support
- Grab with trigger button instead of pinch

### If glTF Won't Load

**Backup**: Use pre-placed primitive
- Have a scene with a simple cube as the "duct"
- Same interaction, less impressive visuals
- Say: "In production, this would be your exported Revit model"

### If ADB Connection Fails

**Backup**: Pre-copy a JSON file
- Have a sample-edits.json ready on the Windows PC
- Say: "For time, I've pre-copied the edit log"
- Proceed with Revit part

### If Revit Plugin Crashes

**Backup**: Show the code
- Open Visual Studio
- Walk through the code logic
- Manually edit element position in Revit
- Say: "The plugin automates what I just did manually"

### If Element Not Found

**Backup**: Manual element selection
- Use Revit selection to identify element
- Show that the movement vector is correct
- Explain name matching challenges

---

## Key Talking Points

### Technical Highlights
- "Uses Meta's hand tracking SDK for natural interaction"
- "glTF is an open standard supported by many BIM tools"
- "JSON provides a simple, extensible interchange format"
- "Revit API allows programmatic model manipulation"

### Future Vision
- "Imagine multiple team members in the same VR space"
- "Real-time sync means changes appear instantly in Revit"
- "Clash detection feedback directly in VR"
- "Full BIM data, not just geometry"

### Differentiators
- "Unlike view-only VR, this is bidirectional"
- "Native Revit integration, not a silo"
- "Hand tracking for natural interaction"
- "Open formats for interoperability"

---

## Timing Guide

| Segment | Duration | Running Total |
|---------|----------|---------------|
| Introduction | 2 min | 2 min |
| VR Experience | 5 min | 7 min |
| Data Transfer | 3 min | 10 min |
| Revit Integration | 4 min | 14 min |
| Wrap Up | 1 min | 15 min |

**Note**: Keep VR portion focused. It's impressive but can lose non-VR audience if too long.

---

## Post-Demo Notes

After the demo:
1. Save any interesting JSON files for reference
2. Note any bugs or friction points
3. Record audience questions for FAQ
4. Screenshot the final Revit state
5. Clear the edit log for next demo
