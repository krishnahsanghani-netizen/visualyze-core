# Architecture Overview

## Summary

Visualyze Core-Loop MVP is a two-part system:
- Unity VR client for interaction and edit logging
- Revit plugin for applying edits back to the BIM model

Data flows one way in this MVP: VR edits are written to JSON and then applied in Revit.

## Data Flow

1. Revit model is exported to glTF.
2. Unity loads the glTF at runtime.
3. User grabs and moves an element in VR.
4. Unity logs the movement to `visualyze_edits.json`.
5. Revit plugin reads the JSON and moves the element.

## VR Client Components

- `ModelLoader`: Loads the glTF model and marks interactable elements.
- `HandGrabber`: Detects pinch gestures and handles grab/release.
- `EditLogger`: Persists edits to JSON with timestamps.
- `ElementIdentifier`: Normalizes element names for matching.
- `VRDebugUI`: Optional in-headset status display.
- `GestureController`: Optional undo trigger via gesture or controller.

## Revit Plugin Components

- `RevitEditApplier`: External command to read JSON and move elements.
- `EditLog`: JSON model for deserialization and movement vector helpers.

## Coordinate Systems

Unity uses Y-up coordinates. Revit uses Z-up coordinates. The plugin supports two modes:
- `UnityNative`: Convert Unity Y-up to Revit Z-up during apply.
- `PreConverted`: Assume Unity already exported Revit coordinates.

Keep the Unity export and Revit import modes aligned to avoid axis inversions.
