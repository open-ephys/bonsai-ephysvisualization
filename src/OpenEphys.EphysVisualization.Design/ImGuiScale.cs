using System;
using Hexa.NET.ImGui;

namespace OpenEphys.EphysVisualization.Design
{
    /// <summary>
    /// Provides the scale at which the current ImGui context is drawn, for sizes in pixels to follow the display's.
    /// </summary>
    /// <remarks>
    /// ImGui scales text and its own widgets by itself. A size that a GUI gives in pixels, such as the width of a
    /// panel or an input field, is for a display at 100% and has to go through <see cref="Px"/>, unless it is
    /// derived from the font size or the style.
    /// </remarks>
    public static class ImGuiScale
    {
        /// <summary>
        /// Gets the scale factor of the current ImGui context: 1 at 100%, 1.5 at 150%.
        /// </summary>
        public static float Factor => ImGui.GetStyle().FontScaleDpi;

        /// <summary>
        /// Converts a size in pixels at 100% to pixels in the current ImGui context.
        /// </summary>
        /// <param name="size">The size, in pixels at 100%.</param>
        /// <returns>The size in pixels, which may be a fraction of one.</returns>
        public static float Px(float size) => size * Factor;

        /// <summary>
        /// Converts the weight of a line to whole pixels, and at least one, since a line on a fraction of a pixel is
        /// blurred.
        /// </summary>
        internal static float Line(float weight) => Math.Max(1, MathF.Round(Px(weight)));

        /// <summary>
        /// Scales the current ImGui context, from the style and drag threshold it has at 100%.
        /// </summary>
        internal static unsafe void Apply(in ImGuiStyle style, float dragThreshold, float factor)
        {
            var current = ImGui.GetStyle();
            *current.Handle = style;
            current.ScaleAllSizes(factor);
            current.FontScaleDpi = factor;
            ImGui.GetIO().MouseDragThreshold = dragThreshold * factor;
        }
    }
}
