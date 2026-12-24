using System;
using System.IO;
using System.Runtime.InteropServices;
using Hexa.NET.ImGui;

namespace OpenEphys.EphysVisualization.Design
{
    /// <summary>
    /// The font of every GUI drawn with this library: Inter, embedded in this assembly.
    /// </summary>
    internal static class UiFont
    {
        /// <summary>
        /// The size of the text at 100%, in pixels.
        /// </summary>
        internal const float Size = 14;

        // NB: the width of the font's widest digit, as a fraction of its size.
        const float DigitWidth = 0.534f;

        static readonly Lazy<byte[]> data = new(Read);

        // NB: never freed, since ImGui may hold on to it for as long as a font.
        static readonly Lazy<IntPtr> digits = new(() =>
        {
            var range = new int[] { '0', '9', 0 };
            var memory = Marshal.AllocHGlobal(range.Length * sizeof(int));
            Marshal.Copy(range, 0, memory, range.Length);
            return memory;
        });

        /// <summary>
        /// Adds the font to the current ImGui context, as its default if it is the first.
        /// </summary>
        /// <remarks>
        /// The digits are all given the width of the widest, since a reading that changes as it is watched would
        /// otherwise move about. ImGui draws a character from the first source that has it, so the first leaves out
        /// the digits for the second to give.
        /// </remarks>
        internal static unsafe void Load()
        {
            var fonts = ImGui.GetIO().Fonts;
            var config = ImGui.ImFontConfig();
            try
            {
                config.GlyphExcludeRanges = (uint*)digits.Value;
                Add(fonts, config);

                config.GlyphExcludeRanges = null;
                config.MergeMode = true;
                config.GlyphMinAdvanceX = config.GlyphMaxAdvanceX = DigitWidth * Size;
                Add(fonts, config);
            }
            finally
            {
                config.Destroy();
            }
        }

        static unsafe void Add(ImFontAtlasPtr fonts, ImFontConfigPtr config)
        {
            // NB: ImGui reads characters from this memory as they are first drawn, and frees it with the context, so
            // it must come from ImGui's own allocator.
            var bytes = data.Value;
            var memory = ImGui.MemAlloc((nuint)bytes.Length);
            Marshal.Copy(bytes, 0, (IntPtr)memory, bytes.Length);
            fonts.AddFontFromMemoryTTF(memory, bytes.Length, Size, config);
        }

        static byte[] Read()
        {
            const string Name = "OpenEphys.EphysVisualization.Design.Fonts.Inter.ttf";
            using var stream = typeof(UiFont).Assembly.GetManifestResourceStream(Name)
                ?? throw new InvalidOperationException($"The font '{Name}' is not embedded in the assembly.");
            using var memory = new MemoryStream();
            stream.CopyTo(memory);
            return memory.ToArray();
        }
    }
}
