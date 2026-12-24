using System;
using System.Linq;
using System.Numerics;
using Hexa.NET.ImGui;
using Xunit;

namespace OpenEphys.EphysVisualization.Design.Tests
{
    [Collection(ImGuiCollection.Name)]
    public sealed class DisplayScaleTests : IDisposable
    {
        const int Channels = 64;
        const int SampleRate = 1000;

        readonly ImGuiHarness imgui = new();
        readonly WaveformScope settings = new() { Timebase = 1, FitChannels = false, ChannelHeight = 25 };
        readonly ImGuiWaveformPanel panel;
        readonly Action draw;

        public DisplayScaleTests()
        {
            panel = new ImGuiWaveformPanel(settings, 12 * SampleRate * Channels * sizeof(float), maxColumns: 2000);
            draw = () => panel.Draw();
            TestSignal.Feed(TestSignal.Random(Channels, 5 * SampleRate), new[] { 100 }, block => panel.Update(block, SampleRate));
        }

        public void Dispose()
        {
            panel.Dispose();
            imgui.Dispose();
        }

        void Scale(float factor)
        {
            imgui.Scale(factor);
            imgui.Frames(3, draw);
        }

        // NB: as ImGui does to the sizes of a style it scales.
        static Vector2 Truncated(Vector2 size) => new(MathF.Floor(size.X), MathF.Floor(size.Y));

        [Theory]
        [InlineData(1f)]
        [InlineData(1.5f)]
        [InlineData(2f)]
        public void TextAndStyle_FollowTheScale(float factor)
        {
            var padding = ImGui.GetStyle().FramePadding;
            Scale(factor);

            imgui.Frame(() =>
            {
                Assert.Equal(UiFont.Size * factor, ImGui.GetFontSize());
                Assert.Equal(Truncated(padding * factor), ImGui.GetStyle().FramePadding);
                Assert.Equal(factor, ImGuiScale.Factor);
                Assert.Equal(10 * factor, ImGuiScale.Px(10));
            });
        }

        [Fact]
        public void ANewScale_ReplacesTheLast()
        {
            var padding = ImGui.GetStyle().FramePadding;
            var threshold = ImGui.GetIO().MouseDragThreshold;

            Scale(2);
            Scale(1.5f);
            Assert.Equal(Truncated(padding * 1.5f), ImGui.GetStyle().FramePadding);
            Assert.Equal(threshold * 1.5f, ImGui.GetIO().MouseDragThreshold);

            Scale(1);
            Assert.Equal(padding, ImGui.GetStyle().FramePadding);
            Assert.Equal(threshold, ImGui.GetIO().MouseDragThreshold);
        }

        [Theory]
        [InlineData(1f)]
        [InlineData(1.25f)]
        [InlineData(2f)]
        public void Digits_AreAllAsWide(float factor)
        {
            imgui.Scale(factor);
            imgui.Frame(() =>
            {
                var widths = "0123456789".Select(digit => ImGui.CalcTextSize(new string(digit, 20)).X).Distinct();
                Assert.Single(widths);
                Assert.NotEqual(ImGui.CalcTextSize("iiii").X, ImGui.CalcTextSize("MMMM").X);
            });
        }

        [Theory]
        [InlineData(1f)]
        [InlineData(1.25f)]
        [InlineData(1.5f)]
        [InlineData(1.75f)]
        [InlineData(2f)]
        public void ChannelHeight_IsInPixelsAt100Percent(float factor)
        {
            Scale(factor);
            Assert.Equal(25, panel.ChannelHeight);
            Assert.Equal(25 * factor, panel.Rows().RowHeight);

            // NB: each step has to land on a multiple of five exactly, or the next one would only undo the rounding.
            imgui.MoveMouse(ImGuiHarness.DisplaySize / 2, draw);
            foreach (var height in new[] { 30, 35, 40 })
            {
                imgui.Key(ImGuiKey.ModCtrl, ImGuiKey.W, draw);
                Assert.Equal(height, panel.ChannelHeight);
                Assert.Equal(height, settings.ChannelHeight);
            }
            imgui.Frame(draw);
            Assert.Equal(40 * factor, panel.Rows().RowHeight);
        }

        [Fact]
        public void TheFitHeight_FillsThePlot_AtAnyScale()
        {
            panel.FitChannels = true;
            foreach (var factor in new[] { 1, 1.5f, 2 })
            {
                Scale(factor);
                var rows = panel.Rows();
                Assert.Equal(rows.Bottom - rows.Top, Channels * rows.RowHeight, 1);
                Assert.Equal(rows.RowHeight, panel.ChannelHeight * factor, 3);
            }
        }

        [Theory]
        [InlineData(1f)]
        [InlineData(1.5f)]
        [InlineData(2f)]
        public void AControlStripColumn_IsGivenItsWidthAtTheScale(float factor)
        {
            var given = 0f;
            var column = new ControlStripColumn("x", width => given = width, 90);
            var strip = new ImGuiWaveformControlStrip();
            imgui.Scale(factor);
            imgui.Frame(() => strip.Draw(panel, new[] { column }));

            Assert.Equal(90 * factor, given);
        }

        [Theory]
        [InlineData(1f, 1)]
        [InlineData(1.5f, 2)]
        [InlineData(2f, 2)]
        public void TheSweepCursor_CoversWholePixels(float factor, float width)
        {
            Scale(factor);
            var cursor = Assert.Single(ImGuiHarness.Rects(ImGuiPalette.Yellow));

            Assert.Equal(0, cursor.Min.X % 1);
            Assert.Equal(width, cursor.Max.X - cursor.Min.X);
        }

        [Theory]
        [InlineData(1, 1f, 1)]
        [InlineData(1, 1.25f, 1)]
        [InlineData(1, 1.5f, 2)]
        [InlineData(1, 2f, 2)]
        [InlineData(3, 1.25f, 4)]
        [InlineData(1, 0.5f, 1)]
        public void ALine_IsWholePixels_AndAtLeastOne(float weight, float factor, float expected)
        {
            imgui.Scale(factor);
            Assert.Equal(expected, ImGuiScale.Line(weight));
        }
    }
}
