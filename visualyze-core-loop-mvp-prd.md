# Visualyze Core-Loop MVP PRD

## Goal
Build a focused prototype where:
- A Revit model is exported to glTF.
- The model loads into a Unity VR app on Quest.
- User can grab and move one element (duct) with hand tracking.
- The move is logged in JSON.
- A Revit plugin reads JSON and moves the element in the Revit model.

## Tech Stack
- Unity 2022 LTS + Meta XR All-in-One SDK (hand tracking).
- C# scripts in Unity for grabbing and logging edits.
- Revit 2025 + C# add-in using Revit API (ElementTransformUtils.MoveElement).
- glTF export plugin from Revit to Unity.
- JSON for data exchange.

## Core Loop
1. Export Revit model to glTF.
2. Open VR app → model loads.
3. Pinch duct → move it → release.
4. Unity writes JSON with original & new positions.
5. Revit command reads JSON and moves the duct.

## Must-Haves
- Hand tracking working in Unity.
- Revit model visible in VR.
- One object grab/move interaction.
- JSON edit file generated.
- Revit plugin that moves matching element based on JSON.

## Nice-to-Haves (NOT required)
- Proper unit/coordinate conversion.
- Snapping/constraints.
- Multiple elements.
- Any backend.

## Milestones
- M1: Model loads in VR + hands visible.
- M2: Duct can be grabbed and moved with hands.
- M3: JSON logging of the move.
- M4: Revit plugin applies the move.
- M5: Screen-recorded demo of full loop.
