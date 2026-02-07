using System.Collections.Generic;

namespace VisualyzePlugin
{
    /// <summary>
    /// POCO classes for deserializing the JSON edit log from VR.
    /// </summary>
    public class EditLogFile
    {
        public List<EditEntry> edits { get; set; } = new List<EditEntry>();
    }

    /// <summary>
    /// Represents a single edit entry from the VR application.
    /// </summary>
    public class EditEntry
    {
        /// <summary>
        /// Name of the element that was moved.
        /// </summary>
        public string element_name { get; set; }

        /// <summary>
        /// Original position in Unity coordinates (meters).
        /// Array of [x, y, z].
        /// </summary>
        public double[] original_position { get; set; }

        /// <summary>
        /// New position after the move in Unity coordinates (meters).
        /// Array of [x, y, z].
        /// </summary>
        public double[] new_position { get; set; }

        /// <summary>
        /// ISO 8601 timestamp of when the edit was made.
        /// </summary>
        public string timestamp { get; set; }

        /// <summary>
        /// Calculates the movement vector in meters.
        /// </summary>
        public double[] GetMovementVector()
        {
            if (original_position == null || new_position == null ||
                original_position.Length < 3 || new_position.Length < 3)
            {
                return new double[] { 0, 0, 0 };
            }

            return new double[]
            {
                new_position[0] - original_position[0],
                new_position[1] - original_position[1],
                new_position[2] - original_position[2]
            };
        }

        /// <summary>
        /// Calculates the movement vector converted to Revit feet.
        /// 1 meter = 3.28084 feet
        /// </summary>
        public double[] GetMovementVectorFeet()
        {
            const double METERS_TO_FEET = 3.28084;
            double[] meters = GetMovementVector();

            return new double[]
            {
                meters[0] * METERS_TO_FEET,
                meters[1] * METERS_TO_FEET,
                meters[2] * METERS_TO_FEET
            };
        }
    }
}
