using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Script.Serialization;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace VisualyzePlugin
{
    /// <summary>
    /// Revit external command that reads VR edit logs and applies element movements.
    /// </summary>
    [Transaction(TransactionMode.Manual)]
    [Regeneration(RegenerationOption.Manual)]
    public class RevitEditApplier : IExternalCommand
    {
        // Hardcoded path for JSON file
        private const string DEFAULT_JSON_PATH = @"C:\VisualyzeEdits\visualyze_edits.json";

        // Unit conversion: 1 meter = 3.28084 feet
        private const double METERS_TO_FEET = 3.28084;

        // Coordinate system mode - change this based on how Unity exports coordinates
        private enum CoordinateMode
        {
            UnityNative,     // Unity Y-up, need to convert
            PreConverted     // Already converted to Revit coordinates in Unity
        }

        private readonly CoordinateMode _coordinateMode = CoordinateMode.UnityNative;

        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIApplication uiApp = commandData.Application;
            UIDocument uiDoc = uiApp.ActiveUIDocument;
            Document doc = uiDoc.Document;

            try
            {
                // Check if file exists
                if (!File.Exists(DEFAULT_JSON_PATH))
                {
                    TaskDialog.Show("Visualyze",
                        $"Edit log file not found at:\n{DEFAULT_JSON_PATH}\n\n" +
                        "Please copy the JSON file from Quest to this location.\n\n" +
                        "Steps:\n" +
                        "1. On Mac: adb pull /sdcard/Android/data/com.visualyze.mvp/files/visualyze_edits.json ./\n" +
                        "2. Copy the file to C:\\VisualyzeEdits\\");
                    return Result.Failed;
                }

                // Read and parse JSON file
                EditLogFile editLog = ReadEditLog();
                if (editLog == null || editLog.edits == null || editLog.edits.Count == 0)
                {
                    TaskDialog.Show("Visualyze", "No edits found in the log file.");
                    return Result.Succeeded;
                }

                // Show confirmation dialog
                TaskDialogResult confirmResult = TaskDialog.Show("Visualyze",
                    $"Found {editLog.edits.Count} edit(s) to apply.\n\nProceed?",
                    TaskDialogCommonButtons.Yes | TaskDialogCommonButtons.No);

                if (confirmResult != TaskDialogResult.Yes)
                {
                    return Result.Cancelled;
                }

                int successCount = 0;
                int failCount = 0;
                List<string> errors = new List<string>();
                List<string> successes = new List<string>();

                using (Transaction trans = new Transaction(doc, "Apply Visualyze VR Edits"))
                {
                    trans.Start();

                    foreach (EditEntry edit in editLog.edits)
                    {
                        try
                        {
                            bool success = ApplyEdit(doc, edit, out string resultMessage);
                            if (success)
                            {
                                successCount++;
                                successes.Add(resultMessage);
                            }
                            else
                            {
                                failCount++;
                                errors.Add(resultMessage);
                            }
                        }
                        catch (Exception ex)
                        {
                            failCount++;
                            errors.Add($"{edit.element_name}: {ex.Message}");
                        }
                    }

                    if (successCount > 0)
                    {
                        trans.Commit();
                    }
                    else
                    {
                        trans.RollBack();
                    }
                }

                // Show results
                string resultMessageText = $"Applied {successCount} edit(s) successfully.";

                if (successes.Count > 0 && successes.Count <= 5)
                {
                    resultMessageText += "\n\nMoved:\n" + string.Join("\n", successes);
                }

                if (failCount > 0)
                {
                    resultMessageText += $"\n\nFailed: {failCount}\n" + string.Join("\n", errors.Take(10));
                    if (errors.Count > 10)
                    {
                        resultMessageText += $"\n... and {errors.Count - 10} more errors.";
                    }
                }

                TaskDialog.Show("Visualyze Results", resultMessageText);

                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                message = $"Error applying edits: {ex.Message}\n\n{ex.StackTrace}";
                TaskDialog.Show("Visualyze Error", message);
                return Result.Failed;
            }
        }

        private EditLogFile ReadEditLog()
        {
            string json = File.ReadAllText(DEFAULT_JSON_PATH);
            var serializer = new JavaScriptSerializer();
            return serializer.Deserialize<EditLogFile>(json);
        }

        private bool ApplyEdit(Document doc, EditEntry edit, out string resultMessage)
        {
            // Find element by name
            Element element = FindElementByName(doc, edit.element_name);

            if (element == null)
            {
                resultMessage = $"Element not found: {edit.element_name}";
                return false;
            }

            // Calculate movement vector
            double[] movementMeters = edit.GetMovementVector();
            double[] movementFeet = new double[]
            {
                movementMeters[0] * METERS_TO_FEET,
                movementMeters[1] * METERS_TO_FEET,
                movementMeters[2] * METERS_TO_FEET
            };

            XYZ movement;

            switch (_coordinateMode)
            {
                case CoordinateMode.PreConverted:
                    // Coordinates are already in Revit space (X, Y, Z)
                    movement = new XYZ(movementFeet[0], movementFeet[1], movementFeet[2]);
                    break;

                case CoordinateMode.UnityNative:
                default:
                    // Unity Y-up to Revit Z-up conversion
                    // Unity (X, Y, Z) -> Revit (X, -Z, Y)
                    //
                    // Explanation:
                    // - Unity X (right) = Revit X (right) - same
                    // - Unity Y (up) = Revit Z (up) - vertical axis
                    // - Unity Z (forward) = Revit -Y (back) - forward direction flipped
                    //
                    // Note: This assumes glTF was exported with default orientation.
                    // If your exporter uses different conventions, adjust accordingly.
                    movement = new XYZ(
                        movementFeet[0],         // X stays X
                        -movementFeet[2],        // Unity Z -> Revit -Y
                        movementFeet[1]          // Unity Y -> Revit Z
                    );
                    break;
            }

            // Check if movement is significant
            if (movement.GetLength() < 0.001) // Less than 0.001 feet = ~0.3mm
            {
                resultMessage = $"{edit.element_name}: Movement too small, skipped";
                return false;
            }

            // Move the element
            ElementTransformUtils.MoveElement(doc, element.Id, movement);

            double distanceFeet = movement.GetLength();
            double distanceMeters = distanceFeet / METERS_TO_FEET;

            resultMessage = $"{element.Name} moved {distanceMeters:F2}m ({distanceFeet:F2}ft)";
            return true;
        }

        private Element FindElementByName(Document doc, string name)
        {
            if (string.IsNullOrEmpty(name))
                return null;

            // Search order:
            // 1. Ducts (most likely for MEP)
            // 2. Flex ducts
            // 3. Duct fittings
            // 4. Pipes
            // 5. All other elements

            var categoriesToSearch = new[]
            {
                BuiltInCategory.OST_DuctCurves,
                BuiltInCategory.OST_FlexDuctCurves,
                BuiltInCategory.OST_DuctFitting,
                BuiltInCategory.OST_DuctAccessory,
                BuiltInCategory.OST_PipeCurves,
                BuiltInCategory.OST_FlexPipeCurves,
                BuiltInCategory.OST_PipeFitting,
                BuiltInCategory.OST_MechanicalEquipment
            };

            foreach (var category in categoriesToSearch)
            {
                try
                {
                    FilteredElementCollector collector = new FilteredElementCollector(doc)
                        .OfCategory(category)
                        .WhereElementIsNotElementType();

                    foreach (Element elem in collector)
                    {
                        if (MatchesName(elem, name))
                        {
                            return elem;
                        }
                    }
                }
                catch
                {
                    // Category might not exist in this project, continue
                }
            }

            // Fallback: search all model elements
            FilteredElementCollector allCollector = new FilteredElementCollector(doc)
                .WhereElementIsNotElementType()
                .WhereElementIsViewIndependent();

            foreach (Element elem in allCollector)
            {
                if (MatchesName(elem, name))
                {
                    return elem;
                }
            }

            return null;
        }

        private bool MatchesName(Element elem, string name)
        {
            if (elem == null)
                return false;

            string nameLower = name.ToLowerInvariant();

            // Check element name (exact match first)
            string elemName = elem.Name;
            if (!string.IsNullOrEmpty(elemName))
            {
                if (elemName.Equals(name, StringComparison.OrdinalIgnoreCase))
                    return true;
            }

            // Check Mark parameter (commonly used for custom identification)
            Parameter markParam = elem.get_Parameter(BuiltInParameter.ALL_MODEL_MARK);
            if (markParam != null)
            {
                string mark = markParam.AsString();
                if (!string.IsNullOrEmpty(mark))
                {
                    if (mark.Equals(name, StringComparison.OrdinalIgnoreCase))
                        return true;
                }
            }

            // Check Comments parameter
            Parameter commentsParam = elem.get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
            if (commentsParam != null)
            {
                string comments = commentsParam.AsString();
                if (!string.IsNullOrEmpty(comments))
                {
                    if (comments.Equals(name, StringComparison.OrdinalIgnoreCase))
                        return true;
                }
            }

            // Partial match on element name (for glTF naming variations)
            if (!string.IsNullOrEmpty(elemName))
            {
                // Check if either contains the other
                if (elemName.ToLowerInvariant().Contains(nameLower))
                    return true;
                if (nameLower.Contains(elemName.ToLowerInvariant()))
                    return true;

                // Check for ID in brackets: "Duct [12345]" matches "12345"
                if (elemName.Contains("[") && elemName.Contains("]"))
                {
                    int start = elemName.LastIndexOf('[');
                    int end = elemName.LastIndexOf(']');
                    if (start >= 0 && end > start)
                    {
                        string idPart = elemName.Substring(start + 1, end - start - 1);
                        if (idPart.Equals(name, StringComparison.OrdinalIgnoreCase))
                            return true;
                    }
                }

                // Check for underscore-separated ID: "Duct_12345" matches "12345"
                string[] parts = elemName.Split('_');
                foreach (string part in parts)
                {
                    if (part.Equals(name, StringComparison.OrdinalIgnoreCase))
                        return true;
                }
            }

            return false;
        }
    }
}
