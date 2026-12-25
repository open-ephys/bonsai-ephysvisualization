---
uid: ephysvis-waveform-scope
title: Waveform Scope
---

# Waveform Scope

The [WaveformScope](xref:OpenEphys.EphysVisualization.Design.WaveformScope) node shows a sequence of matrices as a live multichannel waveform display. Each matrix is one block of samples, with one row per channel and one column per sample. The node passes its input through unchanged, so it can sit anywhere in a workflow, and its display opens like any other visualizer. Its settings are standard operator properties and are saved in the .bonsai workflow file.

## Getting started

The following workflow plays back a NeuropixelsV2 recording, saved by the Open Ephys GUI as 384 channels of signed 16-bit samples at 30 kHz, with MatrixReader, and loops it with Repeat. To use it, set the reader's Path to a recording of your own, and its ChannelCount, SampleRate and Depth to match it.

:::workflow
![A Neuropixels recording played from a file into WaveformScope](~/workflows/npx2-playback.bonsai)
:::

The WaveformScope's settings describe the samples it is given:

- SampleRate is left at its default of 30000, the recording's rate.
- Scale is 0.195, the microvolts each count stands for in this recording, so the amplitudes shown are in microvolts.
- Offset is left at 0, since the samples are signed and centered on zero.
- SaturationLow and SaturationHigh are left empty, so a channel is marked as clipping when a sample reaches −32768 or 32767, the limits of 16-bit samples.

The viewer opens by double-clicking the WaveformScope node while the workflow is running. It can be closed and reopened during a run. When closed, it consumes virtually no resources. To open it when the workflow starts, including when Bonsai runs without the editor (`--no-editor`), place Bonsai's VisualizerWindow operator after the node; its properties set the window's position and size.

Every control has a tooltip, shown when the pointer rests on it for a moment, saying what it does and naming its keys and gestures.

## Layout

The WaveformScope is divided into three parts ([](#fig-window)).

^^^
![The WaveformScope window with its three parts outlined and named](~/images/waveform-scope/window.png){#fig-window}
^^^ The window shows 64 channels of a NeuropixelsV2 recording at a 1 s timebase, fitted to the plot.

- The plot shows each channel as a trace, or as a row of color in the heatmap, against time (see [Plot](#plot)).
- The control panel shows and sets the display settings (see [Control panel](#control-panel)).
- In the pause and record bar, Pause holds the display still, and the record bar under it shows how much recent signal there is to look back through (see [Pause and the record bar](#pause-and-the-record-bar)).

The NeuropixelsV2 recording in the figures and videos on this page is of area CA1 of mouse hippocampus, recorded with a quad-shank probe, from [DANDI:001470](https://dandiarchive.org/dandiset/001470/draft) (Mohapatra, Leaman, Janssen, Baker, and van der Meer, CC BY 4.0), converted to microvolts and high-pass filtered at 300 Hz.

### Plot

What is drawn in and around the plot in every view is described below, grouped by what it tells you ([](#fig-paused)). The expanded channel and the heatmap have sections of their own, [Expanded channel](#expanded-channel) and [Heatmap](#heatmap).

^^^
![The plot, paused](~/images/waveform-scope/npx2_plot-paused.png){#fig-paused}
^^^ The view is paused just after the sweep cursor passed the middle of the plot. Channels 52, 63 and 65 are hidden, so their labels are dimmed and their rows are empty. Channel 57 is selected, so its label is boxed and a band lies behind its row, and the pointer rests on channel 55, so its label is filled and the readout gives its values.

#### Live and paused

When the display is live, new samples are written across the plot from left to right, in sweeps. At short timebases, where a sweep would be too fast to follow, each frame instead shows the last whole sweep, so the traces appear complete at once, as on a triggered scope (see [How the display is drawn](#how-the-display-is-drawn)). When the display is paused, it holds still, and can be moved back through the record of recent signal (see [Pause and the record bar](#pause-and-the-record-bar)).

| Element | Description |
|---|---|
| Time labels | The time labels run above the plot. For live data, they show the time since the start of the sweep. When the display is paused, they show the time before the moment of pausing. |
| Sweep cursor | The sweep cursor is a yellow line. For live data, it marks where new samples are being written. When the display is paused, it marks where the display stopped. It is hidden while a sweep is too fast to follow, when the last whole sweep is shown instead (see [How the display is drawn](#how-the-display-is-drawn)). |
| Frozen tail shading | When the display is paused, the part of the plot right of the sweep cursor, which shows the previous sweep, is darkened. |
| Time scroll bar | The time scroll bar below the plot shows where the screen sits in the record. While the display is paused, it can be dragged to move through time. |
| Divisions | Dim dotted lines divide the plot into ten divisions of time across it and, on an expanded channel, ten divisions of amplitude down it. |

#### Channels

Each channel has a row, labeled on its left. A channel can be hidden, selected for the cursors to read, and read under the pointer.

| Element | Description |
|---|---|
| Channel labels | The channel labels run down the left of the plot. The labels of hidden channels are dimmed ([](#fig-paused)). The hovered channel's label is filled in its trace color, and the label of the channel the cursors read is filled the same way and boxed. On rows shorter than the text, only every 2nd, 5th or 10th channel is labeled, but the hovered channel and the one the cursors read always are. |
| Readout | While the pointer is over a channel, the readout in the lower right shows the channel, the time, and the amplitude at the pointer. The channel is left out while a channel is expanded, since it is named in the top left. |

#### Maximize

The maximize button, in the plot's top right corner and faint until hovered, gives the plot the whole window, hiding the control panel. While the plot is maximized, the button shows the restore glyph, which brings the layout back. M does the same.

### Control panel

The control panel is the row of controls under the plot ([](#fig-control-panel)). Each control shows and sets one of the node's display settings.

^^^
![WaveformScope control panel](~/images/waveform-scope/control-strip.png){#fig-control-panel}
^^^ The control panel is shown in trace view, with color groups of 10 channels. Its controls are described left-to-right in the table below.

| Control | Description |
|---|---|
| Collapse arrow | The arrow folds the control panel away, or brings it back. |
| Timebase | Timebase sets the seconds the plot spans, so that one viewer can show signals on very different timescales: from milliseconds, for the shape of a spike or a fast signal, to many seconds, for slow rhythms and how activity changes over time. Type a value, or pick a preset from the arrow. While the display is paused, only the presets the record can fill are offered. |
| Chan. Height | Chan. Height sets the height of each channel's row, in pixels at 100% display scaling, so that a row is as tall to the eye at any scaling. It is never less than the fit height, at which every channel just fills the plot's height (or one pixel of the display, if there are more channels than pixels), and anything that would set it lower sets the fit height instead. The − and + buttons, like Ctrl+Wheel, go to the next lower or higher multiple of 5 px. Fit keeps the height at the fit height, following the window as it is resized, and disables the box; F turns it on or off. Ctrl+Wheel and Ctrl+Drag still change the height, which turns Fit off. |
| Range<br>(trace view) | Range sets the amplitude one channel's row spans, in the units the node's Scale and Offset give. Type a value, or pick a preset from the arrow. The presets step 1, 2.5, 5, 10 through the decades around the current range, so they suit data of any size. Range and Chan. Height together set how tall a waveform is drawn: a row always spans the range, however tall it is, so a taller row magnifies the waveforms as well as spreading them apart. To magnify the waveforms while keeping as many channels on screen, make the range smaller instead. |
| Color<br>(heat map view) | While the heatmap is drawn, Color replaces Range in the same place. An expanded channel is drawn as a trace, so it shows Range even with the heatmap on. Color's bar shows both halves of the colormap, positive above and negative below, and runs from 0 up to the range box at its right end, which works as Range does in trace view. The heatmap keeps a range of its own, so switching between the views restores each one's range. Drag anywhere on the bar to set the threshold, whose value follows the handle: magnitudes at or below it are drawn black, and those above it keep their usual color. |
| Palette | Palette sets the colors of the traces while they are not in color groups: Open Ephys GUI; Glasbey, colors chosen to be told apart, the ones color groups take; or Custom, one color for every trace, picked from the swatch it adds. |
| Color Groups | When Color Groups is checked, consecutive channels share a color in groups of the given size ([](#fig-color-groups)). The − and + buttons step the size. The groups take their colors from a palette of their own, chosen to tell groups apart, whatever Palette is set to. A size at least the channel count draws every channel in one color. Groups show at a glance which channels belong together, even in a crowded plot: for example, the four channels of each tetrode with a size of 4, the two of each stereotrode with 2, or the channels of each shank of a silicon probe with the shank's channel count. The groups follow the order of the input's rows, so channels share a color only if they are consecutive there, and every group has the same size. |
| Heatmap, Cursors, Clipping | Heatmap, key H, draws each channel as a row of color instead of a trace (see [Heatmap](#heatmap)). Cursors, key C, shows or hides the cursors and the cursor table. Clipping, on by default, shows or hides the clipping warning: CLIPPING and the flashing labels (see [Clipping](#clipping)). |

^^^
![Traces in color groups](~/images/waveform-scope/npx2_color-groups.png){#fig-color-groups}
^^^ Channels share colors in groups of 4. At 10 px a row, only every 2nd channel is labeled.

### Pause and the record bar

Pause, in the window's lower right, pauses or resumes the display, as Space does. While the display is paused, it holds still and is redrawn from the record of recent signal, which it can be moved back through to study a moment that has passed (see [Live and paused](#live-and-paused)). Pausing stops only the display: the node keeps passing its input through, so the rest of the workflow, such as acquisition and nodes that save the data, carries on.

^^^
![Pause and the record bar](~/images/waveform-scope/record-bar.png){#fig-record-bar}
^^^ The record is filling: it holds 14.5 s of the 30.0 s it can hold.

The record bar under Pause shows how full the record is, and Record Length gives the seconds it holds out of the seconds it can hold ([](#fig-record-bar)). The record is a ring buffer: once it is full, each new sample replaces the oldest, so it always holds the most recent signal, and the bar stays full. It is not written while the display is paused, and is cleared when the display resumes, so it fills again from empty. How many seconds it can hold follows from the node's HistorySize, the channel count and the sample rate (see [Input properties](#input-properties)).

## Array input

The viewer takes OpenCV matrices. Data held in .NET arrays, such as arrays from a device or a script that never uses OpenCV, can be converted into matrices by Bonsai.Dsp's [ConvertFromArray](xref:Bonsai.Dsp.ConvertFromArray) placed before the viewer. Its Size gives the matrix's width, which is its number of columns, and its height, which is its number of rows. When each channel's samples are stored together, the width is the number of samples in each array and the height is the number of channels:

:::workflow
![Arrays with each channel's samples together, converted for WaveformScope](~/workflows/array-input.bonsai)
:::

Here the arrays come from FunctionGenerator and ConvertToArray, so the workflow runs as it is. Each array holds 300 samples of one sine wave, which ConvertFromArray cuts into 10 rows of 30 samples, so the viewer shows 10 channels sampled at 3 kHz.

When each sample's channels are stored together, so that the channels are interleaved, Size is the other way round, with the channels as the width. Transpose then turns the matrix so that its rows are the channels:

:::workflow
![Interleaved arrays, converted and transposed for WaveformScope](~/workflows/array-input-interleaved.bonsai)
:::

Here the arrays come from the same kind of generator, making a 100 Hz sine wave. Its consecutive values go to the 10 channels in turn, so each channel holds every tenth value, and the viewer shows 10 channels sampled at 3 kHz.

> [!WARNING]
> ConvertFromArray does not check an array's length against Size. It cuts a longer array short, and it reads past the end of a shorter one, so the matrix holds memory that is not part of the array, and Bonsai can crash ([bonsai-rx/bonsai#2678](https://github.com/bonsai-rx/bonsai/issues/2678)). Every array must hold exactly width × height values.

The matrix's depth follows the array's element type, unless ConvertFromArray's Depth is set. SaturationLow and SaturationHigh, when left empty, fall back to the limits of an integer element type, and floating-point arrays are not checked, as with matrix input.

## Settings

Settings are properties of the node. The viewer reads and writes them directly, so a change made in the property grid shows in the viewer at once, and a change made in the viewer is kept when the workflow is saved, including during a run.

> [!NOTE]
> Changes made in the viewer are not saved automatically. Save the workflow to keep them.

Only the [input properties](#input-properties) and [display properties](#display-properties) are saved with the workflow. The view is not: whether the display is paused, where it is scrolled to, the zoom on an expanded channel's amplitude, the expanded and selected channels, the cursors, and the record of recent signal.

A typed value, such as a Timebase or Range, takes effect when the field is left, by pressing Enter or clicking elsewhere.

### Input properties

These properties describe the samples the node is given, and can only be set in the Bonsai editor's property grid: the viewer has no controls for them.

| Property | Description |
|---|---|
| [SampleRate](xref:OpenEphys.EphysVisualization.Design.WaveformScope.SampleRate) | Each channel is sampled at this rate, in Hz, which sets the time axis. |
| [Scale](xref:OpenEphys.EphysVisualization.Design.WaveformScope.Scale), [Offset](xref:OpenEphys.EphysVisualization.Design.WaveformScope.Offset) | What is drawn is (sample − Offset) × Scale, as when turning ADC counts into microvolts. The viewer cannot know what unit that gives, so amplitudes are shown without a unit. The expanded channel's amplitude per division is the one exception, which reads a.u./div, for arbitrary units. |
| [SaturationLow](xref:OpenEphys.EphysVisualization.Design.WaveformScope.SaturationLow), [SaturationHigh](xref:OpenEphys.EphysVisualization.Design.WaveformScope.SaturationHigh) | A channel is marked as clipping when a sample, before Offset and Scale are applied, reaches either of these values (see [Clipping](#clipping)). When they are left empty, the limits of the input's integer type are used, such as 0 and 65535 for unsigned 16-bit samples, and floating point input is not checked. An ADC that does not fill its type, such as a 10-bit ADC in 16-bit samples, never reaches those limits, so for it they need to be set. |
| [HistorySize](xref:OpenEphys.EphysVisualization.Design.WaveformScope.HistorySize) | This is the memory, in megabytes, given to the record of recent signal that a paused view is redrawn from. Each sample is kept as a 4-byte float, so the record holds about HistorySize × 1,048,576 / (channels × 4 × SampleRate) seconds: at the default of 512, 384 channels at 30 kHz hold about 11.7 s. The seconds it holds are shown as Record Length under Pause. |

### Display properties

These properties can also be set in the viewer itself, with the controls listed below, and most with keys and gestures as well (see [Control panel](#control-panel) and [Keys and mouse](#keys-and-mouse)).

| Property | Control |
|---|---|
| [Timebase](xref:OpenEphys.EphysVisualization.Design.WaveformScopeBuilder.Timebase) | Timebase |
| [RangeAmplitude](xref:OpenEphys.EphysVisualization.Design.WaveformScopeBuilder.RangeAmplitude) | Range |
| [RangeHeatmap](xref:OpenEphys.EphysVisualization.Design.WaveformScopeBuilder.RangeHeatmap) | The range box in Color |
| [ChannelHeight](xref:OpenEphys.EphysVisualization.Design.WaveformScopeBuilder.ChannelHeight), [FitChannels](xref:OpenEphys.EphysVisualization.Design.WaveformScopeBuilder.FitChannels) | Chan. Height and Fit |
| [Palette](xref:OpenEphys.EphysVisualization.Design.WaveformScopeBuilder.Palette), [CustomColor](xref:OpenEphys.EphysVisualization.Design.WaveformScopeBuilder.CustomColor) | Palette |
| [ColorGroupingEnabled](xref:OpenEphys.EphysVisualization.Design.WaveformScope.ColorGroupingEnabled), [ColorGrouping](xref:OpenEphys.EphysVisualization.Design.WaveformScope.ColorGrouping) | Color Groups |
| [ShowHeatmap](xref:OpenEphys.EphysVisualization.Design.WaveformScopeBuilder.ShowHeatmap), [ColorThreshold](xref:OpenEphys.EphysVisualization.Design.WaveformScopeBuilder.ColorThreshold) | Heatmap and Color |
| [ShowClipping](xref:OpenEphys.EphysVisualization.Design.WaveformScopeBuilder.ShowClipping) | Clipping |
| [Channels](xref:OpenEphys.EphysVisualization.Design.WaveformScopeBuilder.Channels) | The channel labels, for the channels hidden |
| [Maximized](xref:OpenEphys.EphysVisualization.Design.WaveformScopeBuilder.Maximized) | The maximize button |

## Keys and mouse

The viewer is meant to be driven while watching the data, without reaching for the control panel. The left hand rests near W, A, S and D, and the right hand on the mouse. Almost all actions are bound to a hotkey or mouse gesture. The view can be paused, panned, zoomed and measured in quick strokes, so that an event of interest can be inspected in a few seconds, even with hundreds of channels on screen.

The keys and the mouse follow one scheme:

- W and S, and the wheel, move through the channels. A and D, and the wheel with Shift, move through time, which a paused view can do, since a live one follows the incoming data.
- Shift makes a move larger, most of a screen rather than a channel or a division. On the mouse it turns the wheel sideways, as in other applications.
- Ctrl zooms: with W and S, or the wheel, it sets the channel height; with A and D, or the wheel with Shift as well, it sets the timebase.
- Alt sets the gain, the range, with W and S, the wheel, or a drag.
- With Ctrl or Alt, W, D, wheel up and dragging up magnify; S, A, wheel down and dragging down shrink.

Every key and gesture acts on a setting that a control in the control panel shows, so its effect is always in view and can also be set by hand there.

### Keys

Each key has a single owner in the window, so a key does the same thing wherever the pointer is within it. Keys are ignored while typing in a text field. Keys reach the viewer under the pointer, whichever window has the keyboard.

^^^
![The keyboard, with the keys the viewer answers colored by what they act on](~/images/waveform-scope/keyboard.png){#fig-keyboard}
^^^ The keys, grouped by what they act on. The table below gives each one in full, with when it applies.

| Key | Action | When |
|---|---|---|
| Space | Pause or resume | Always |
| W / S | Scroll the channels up or down by one channel | Always |
| Shift+W / Shift+S | Scroll the channels by most of a screen | Always |
| Ctrl+W / Ctrl+S | Make the channels taller or shorter, to the next multiple of 5 px | No channel expanded |
| Alt+W / Alt+S | Make the range smaller or larger, through its presets | Always |
| A / D | Move back or forward in time by one division | Paused |
| Shift+A / Shift+D | Move back or forward in time by most of a screen | Paused |
| Ctrl+A / Ctrl+D | Lengthen or shorten the timebase, through its presets, about the middle of the plot | Always |
| C | Show or hide the cursors | Always |
| Left / Right | Step the active cursor back or forward by one pixel column | Cursors shown |
| Shift+Left / Shift+Right | Step the active cursor by ten pixel columns | Cursors shown |
| + | Add a cursor in the middle of the plot and make it the active cursor, as + Add cursor does | Cursors shown, fewer than four |
| − or Delete | Remove the active cursor, as its x button does | Cursors shown, the active cursor not the reference |
| H | Switch between traces and the heatmap | More than one channel |
| F | Turn Fit on or off (see Chan. Height) | More than one channel |
| T | Set the longest timebase. While paused, that is the longest the record can fill, so the whole record is in view | Always |
| M | Give the plot the whole window, or restore the layout | Always |
| Q / E | Select the previous or next channel, skipping hidden channels. With a channel expanded, expand that one instead | Always |
| Escape | Clear the selection, or cancel a zoom box being dragged, leaving the selection | Always |
| X | Expand the selected channel, selecting the first shown channel in view if none is, or collapse the expanded one, returning to the view from before the expand, moved only as far as brings the channel into view | More than one channel |

### Mouse

Dragged zooms and gain round to three significant figures, and an axis answers only past a few pixels, so a drag along one barely moves the other.

^^^
![A mouse, with the gestures of each button and the wheel](~/images/waveform-scope/mouse.png){#fig-mouse}
^^^ The mouse gestures, by button. The table below gives each one in full, with where and when it applies.

| Gesture | Where | Action | When |
|---|---|---|---|
| Wheel | Plot or channel labels | Scroll the channels, or on an expanded channel move up or down its amplitudes by a division per notch | Always |
| Shift+Wheel, or a sideways swipe or tilt | Plot or channel labels | Move back or forward in time by a division per notch | Paused |
| Ctrl+Wheel, or a pinch | Plot | Make the channels taller or shorter, to the next multiple of 5 px, keeping the channel under the pointer in place. On an expanded channel, magnify or shrink its amplitude, keeping the value under the pointer in place | Always |
| Ctrl+Shift+Wheel | Plot | Shorten or lengthen the timebase through its presets, keeping the time under the pointer in place while paused | Always |
| Alt+Wheel | Plot | Make the range smaller or larger through its presets | Always |
| Ctrl+Drag | Plot | Drag up or down to make the channels taller or shorter, keeping the channel pressed on in place, or on an expanded channel to magnify or shrink its amplitude, keeping the value pressed on in place. Drag right or left to shorten or lengthen the timebase, keeping the time pressed on in place. A diagonal drag does both | Paused |
| Alt+Drag (vertical) | Plot | Make the range smaller upward, larger downward | Always |
| Right-drag | Plot | Zoom to the box dragged: the timebase to its width, starting at its left edge, and the channels it touches to fill the plot, or on an expanded channel the amplitude to its height. A box no wider than a few pixels leaves the timebase as it is, and one no taller leaves the channels or amplitude, so a flat or narrow box zooms one axis alone. While live, only its height counts, since the sweep moves under its edges: it zooms the channels or amplitude and leaves the timebase. While it is dragged, the box is drawn as it will zoom, across the whole plot along an axis it leaves. Escape cancels it | Always |
| Right double-click | Plot | Zoom all the way out: the longest timebase, every channel fitted to the plot once, leaving Fit as it is, and on an expanded channel its whole range | Always |
| Middle-drag | Plot or channel labels | Grab the plot and move it with the pointer: through the channels, or an expanded channel's amplitudes, and through time while paused | Always |
| Double-click | A channel | Expand the channel to fill the plot, or collapse it, returning to the view from before the expand, moved only as far as brings the channel into view | More than one channel |
| Click / Drag (vertical) | Channel labels | Show the channel, or every channel dragged across, whether hidden or not. A click also selects the channel | No channel expanded |
| Shift+Click / Shift+Drag (vertical) | Channel labels | Hide the channel, or every channel dragged across | No channel expanded |
| Drag | Time scroll bar below the plot | Move through time | Paused |
| Drag (horizontal) | A cursor line | Move the cursor, snapping to the pixel under the pointer | Cursors shown |
| Click | A channel's trace, away from the cursor lines | Select the channel, which the cursors read | No channel expanded |
| Hover | A channel | Show its readout, and, when no channel is expanded, highlight its label and outline its trace, or in the heatmap draw grey lines just above and below its row | Always |

### Navigating the plot

With many channels, the plot can be too crowded to read all at once: each channel gets too few pixels to show a spike's shape, and the sweep writes over a moment before it can be studied. A typical inspection scrolls to the channels of interest, enlarges them, and pauses the display to hold a moment and look back through it. The following video demonstrates this, by going through these steps:

1. Turn the wheel over the plot to scroll through the channels.
1. Hold Ctrl and turn the wheel to make the rows taller or shorter.
1. Hold Alt and turn the wheel to set the range, the amplitude each row spans.
1. Press Space to pause the display.
1. Hold Shift and turn the wheel, or press A and D, to move back and forward in time.
1. Middle-drag to grab the plot and move it through the channels and, while paused, through time, both at once.
1. Right-drag a box to zoom to it: the time it spans fills the plot's width, and the channels it touches fill the plot's height. While live, a zoom box only zooms the channels, since the sweep moves under it. Right double-click to zoom all the way out.

[](#fig-stacked-gestures) takes these steps on a NeuropixelsV2 recording, with the keys that do the same: it moves through the channels and sets their height and gain, then pauses to move back through time and zoom in on a pair of spikes. It zooms with a Ctrl+drag rather than the right-drag of step 7, to show that gesture too (see [Mouse](#mouse)). The keys and buttons pressed are shown on screen, so each step can be matched to the tables above.

^^^
<video id="fig-stacked-gestures" controls preload="metadata" src="../images/waveform-scope/npx2_stacked-view-gestures.webm"></video>
^^^ Navigating a NeuropixelsV2 recording with the keys and mouse: moving through the channels, setting their height and gain, then pausing to move back through time and zoom in on a pair of spikes. The keys and buttons pressed are shown as they are used.

## Expanded channel

An expanded channel fills the plot on its own, with an amplitude axis, so that one channel can be studied closely. Double-click a channel, or select it and press X, to expand it, and do the same to collapse it, which returns to the view from before the expand. While a channel is expanded, Q and E expand the previous or next channel in its place.

The expanded channel's row spans the range, as each row of the stacked view does, so a range set in one view holds in the other. Within the range, the view can be magnified and moved: the wheel moves it up and down the channel's amplitudes, Ctrl+Wheel magnifies it about the pointer, a right-drag zooms to a box, and a right double-click zooms all the way out (see [Mouse](#mouse)). The view never shows more than the range. It belongs to the channel at that range, so expanding another channel, collapsing, or changing the range starts it over.

[](#fig-selection-expansion) selects channels, expands them and zooms in on their spikes.

^^^
<video id="fig-selection-expansion" controls preload="metadata" src="../images/waveform-scope/npx2_selection-expansion.webm"></video>
^^^ Selecting channels of a NeuropixelsV2 recording, expanding them, and zooming in on their spikes in time and amplitude, while stepping through neighboring channels to follow each spike. The keys and buttons pressed are shown as they are used.

| Element | Description |
|---|---|
| Amplitude labels | Labels down the left of the plot give the amplitude of each division. |
| Channel name | The channel name in the top left of the plot gives the channel, the amplitude per division and the time per division. |

With one channel, the viewer always shows it expanded, and it cannot be collapsed ([](#fig-single-channel)). Chan. Height, Fit and Heatmap arrange a stack of channels, so they are disabled, and their keys do nothing. The workflow below makes a single channel: it generates a sine wave with FunctionGenerator, as 8-bit samples at 44.1 kHz, so it needs no hardware or recording.

:::workflow
![Function generator into WaveformScope](~/workflows/function-generator.bonsai)
:::

^^^
![A single expanded channel](~/images/waveform-scope/sine-gen_expanded.png){#fig-single-channel}
^^^ The generated sine wave's one channel is shown expanded, with Chan. Height, Fit and Heatmap disabled.

## Heatmap

The heatmap draws each channel's row as a strip of color instead of a trace, which brings out activity spread across many channels. H, or the Heatmap checkbox, switches to it and back. In the heatmap, Color replaces Range in the control panel, and its bar also sets the threshold below which magnitudes are drawn black (see Color in [Control panel](#control-panel)). The heatmap has its own range, separate from the traces' range, because it usually reads best at a much smaller one: a smaller range raises the contrast, so that spikes reach the bright ends of the colormap and smaller activity becomes visible. Double-click a row to read it as a trace at the traces' range, and double-click again to return.

Compared to traces, the heatmap:

- Fits every channel in the plot at once, a row or two of pixels each, without the rows overlapping.
- Shows the size of the signal as brightness, so large activity stands out at a glance.
- Turns activity that spans many neighboring channels into a single shape, which reads as a picture of activity along a probe when the rows are ordered by depth.

This makes it suited to seeing which channels are active, and when; to telling activity on a few channels apart from artifacts and noise that reach every channel at once, which show as a band down every row; and to spotting channels unlike the rest, such as dead, noisy or offset ones ([](#fig-heatmap-still)).

^^^
![64 channels as a heatmap](~/images/waveform-scope/heatmap.png){#fig-heatmap-still}
^^^ 64 channels of a headstage as a heatmap, fitted to the plot. Spikes on channels 26 to 34 show as bright marks.

Raising the threshold until it is just above the noise turns the background black, leaving only the spikes, each a short mark in its channel's row. The heatmap then reads as a raster plot of the spiking on every channel ([](#fig-heatmap-raster)).

^^^
![The heatmap with its threshold above the noise](~/images/waveform-scope/heatmap-raster.png){#fig-heatmap-raster}
^^^ The same heatmap with its threshold raised to 65 a.u., just above the noise, so that only the spikes keep their color.

[](#fig-heatmap) uses the range and threshold to bring out the spikes in the heatmap.

^^^
<video id="fig-heatmap" controls preload="metadata" src="../images/waveform-scope/npx2_heatmap.webm"></video>
^^^ Switching a NeuropixelsV2 recording to the heatmap, fitting every channel, and setting the range and threshold to bring out the spikes, then expanding active channels to read them as traces, and switching back. The keys and buttons pressed are shown as they are used.

| Element | Description |
|---|---|
| Colors | At each pixel of a row, the color shows whichever of the minimum and maximum lies further from zero, on the icefire colormap. The colormap is black at zero and brightens toward blue below and yellow above, with its ends at plus and minus the range. |
| Threshold | Magnitudes at or below the threshold are black, and those above it keep their usual color, so that only larger activity shows. |
| Rows | Rows sit exactly where the traces do, so switching views keeps every channel in place. |
| Offsets | A channel's offset shows as solid color, so remove it upstream, or with Offset where it is the same on every channel. |

## Cursors

Cursors measure time and amplitude on the selected channel ([](#fig-cursors)). C, or the Cursors checkbox, shows or hides them. They are easiest to use with the display paused, so that what they measure holds still. With them, you can:

- Place up to four cursors, by dragging their lines, and step a cursor a pixel column at a time with the keyboard, onto the tip of a spike.
- Measure each cursor's time and amplitude, and its distance in time and amplitude from a reference cursor, with the frequency that time stands for.
- Read the same times on another channel, since the cursors keep their times when the selection changes.

When a pixel column is drawn from several samples, a cursor reads their minimum and maximum, so a difference is given as a range. To measure a single sample, such as a spike's peak, zoom in until each sample has a pixel column of its own, and step the cursor onto it.

^^^
![Cursors on an expanded channel](~/images/waveform-scope/npx2_cursors.png){#fig-cursors}
^^^ Four cursors sit on successive spikes of channel 57, expanded, each measured from C0, the reference. C2 is the active cursor.

In [](#fig-cursors), the display is paused with channel 57 expanded at a 0.25 s timebase. C0 sits on the trough of a spike, and C1 to C3 on the troughs of the next three. The dimension lines above the plot, and the dt column of the cursor table, give each spike's time after C0's: 45.3, 62.9 and 78.9 ms. Beside each, 1/dt gives the rate that interval stands for. At this timebase each pixel column is drawn from several samples, so each cursor reads two values, the minimum and maximum of its column: C0 reads −225 and −56.9, and the trough is the minimum, −225. For the same reason, dy min and dy max give each cursor's difference from C0 as a range rather than one value.

[](#fig-cursors-video) places cursors on the spikes of one channel, then zooms in until each cursor reads a single sample and steps it onto a trough.

^^^
<video id="fig-cursors-video" controls preload="metadata" src="../images/waveform-scope/npx2_cursors.webm"></video>
^^^ Placing cursors on spikes of a NeuropixelsV2 recording, then zooming in until each pixel column holds a single sample, so that a cursor can be stepped onto a trough exactly. The keys and buttons pressed are shown as they are used.

| Element | Description |
|---|---|
| C0 to C3 | There can be up to four cursors, C0 to C3. C0 is always present while cursors are shown, and the others are added from the cursor table or with +. Dragging a cursor's line moves it, snapping to the pixel under the pointer. |
| Reference | The reference is the cursor the others are measured from, C0 to begin with. It is drawn as a solid line with a filled time label, where the others are dotted and outlined. Clicking a cursor's time label makes it the reference. The reference cannot be removed. |
| Active cursor | The active cursor is the one the Left and Right keys move, one pixel column at a time, or ten with Shift. A pixel column is one sample once the view is zoomed in to a sample per pixel, so a cursor can be stepped onto the tip of a spike. The active cursor is the one last dragged, picked by clicking its time label or its row in the cursor table, or added. Its row in the cursor table is highlighted, and where there is more than one cursor its line is drawn heavier. Removing the active cursor makes the reference active. |
| Time labels | Each cursor's time label sits in the row of time labels, over any it would collide with, and gives the cursor's name and time. Clicking it makes that cursor the reference and the active cursor; where labels overlap, the one on top takes the click. |
| Dimensions | Near the top of the plot, each cursor has a dimension line from the reference to it, with an arrowhead at the cursor. The line is broken around the time between them and its inverse in Hz, which sit on a dark fill so that they read over lines and graticules. |
| Markers and values | Where each cursor crosses the selected channel's trace, markers show the maximum above and the minimum below of what the pixel there is drawn from, or the single sample when the pixel holds one. In the heatmap there is no marker, and the one value the color shows is labeled level with the middle of the row. |
| Selected channel | The cursors read the selected channel, which is chosen by clicking its trace or label, or with Q and E. Its label is boxed, and a faint band lies behind its row; in the heatmap, which would cover the band, white lines lie just above and below the row instead. With none selected, turning the cursors on or pressing X selects the first shown channel in view. Escape clears the selection, as does hiding the channel. With a channel expanded, its name is given in the top left of the plot. |
| Cursor table | The cursor table, in the lower left of the plot, gives each cursor's readings in numbers (see [Cursor table](#cursor-table)). |

### Cursor table

The cursor table, in the lower left of the plot, gives each cursor's readings on the selected channel, one row per cursor ([](#fig-cursor-table)).

^^^
![Cursor table](~/images/waveform-scope/cursor-table.png){#fig-cursor-table}
^^^ The cursor table is shown with four cursors, at several samples per pixel. C0 is both the reference and the active cursor.

| Element | Description |
|---|---|
| Channel label | The label gives the selected channel, which the cursors read, or No channel when none is selected. |
| C0 to C3 buttons | While the display is paused, each cursor's button centers the screen on that cursor, which reaches a cursor that is off the screen. The reference's button is filled, as its time label is. |
| Active row | The active cursor's row is highlighted. Clicking anywhere else on a row makes its cursor the active cursor. |
| t (s) | This column gives each cursor's time in seconds, as its time label does. |
| dt (ms) | This column gives each cursor's time from the reference in milliseconds, which is negative before the reference. It is blank for the reference itself. |
| 1/dt (Hz) | This column gives the inverse of dt, in Hz, which is the frequency of a signal whose period spans the two cursors. |
| min, max | These columns give the minimum and maximum of the samples the cursor's pixel column is drawn from, in the signal's units. At one sample per pixel, and always in the heatmap, the two are one value, and a single column, y, gives it instead. |
| dy min, dy max | These bound how far the signal at a cursor may differ from the signal at the reference. A cursor reads what its pixel is drawn from, which spans the signal's minimum to maximum over the samples it covers, so the true difference between the two cursors lies somewhere from dy min (this cursor's minimum less the reference's maximum) to dy max (this cursor's maximum less the reference's minimum). The range narrows as zooming in puts fewer samples in each pixel. At one sample per pixel, and always in the heatmap, the two are equal, and a single column, dy, gives the difference instead. |
| x | The x button removes that cursor. The reference has none, since it cannot be removed. |
| + Add cursor | This button adds a cursor in the middle of the screen and makes it the active cursor. It is disabled at four cursors. |
| Home | Home brings the cursors to the middle of the screen, keeping their spacing, or spreads them evenly if they span more than the screen. |

## Clipping

When a signal is larger than the hardware can digitize, the channel clips: its waveform runs flat along the limit, and the signal beyond it is lost from the recording, so spikes on a clipping channel are cut off. With many channels on screen, a clipping one is easy to miss, so the viewer warns of it. A channel is marked as clipping when a sample reaches the node's saturation limits, so set them to match the hardware (see [Input properties](#input-properties)). While any channel has clipped within the last second of data, CLIPPING flashes in the plot's top right corner, beside the maximize button, and that channel's label flashes red in step with it, written even where labels are thinned out ([](#fig-clipping)). Clicking CLIPPING brings the first clipping channel to the middle of the plot, or expands it where a channel is expanded ([](#fig-clipping-expanded)).

Each channel's second starts again whenever it clips, and counts data, not wall time, so the marks also stay while no data arrives. When the display is paused, the marks stay as they were when it was paused and stop flashing, so the channels that were clipping stay marked, steadily, while the paused view is studied. Hidden channels raise no warning, so hiding a channel that is always clipping silences it, and the Clipping checkbox silences them all.

The examples below come from a live NeuropixelsV1 probe left floating, out of tissue, with its gain set to 3000 so that its channels would clip. That is not a sensible way to run a probe; it was done only to show the warning.

^^^
![The clipping warning](~/images/waveform-scope/npx1_clipping.png){#fig-clipping}
^^^ CLIPPING shows in the plot's top right, and the labels of channels 32 and 37, which clipped, flash red.

^^^
![An expanded clipping channel](~/images/waveform-scope/npx1_clipping-expanded.png){#fig-clipping-expanded}
^^^ With a clipping channel expanded, its trace runs flat along the top of the ADC's range while it clips.

## How the display is drawn

This section describes what the viewer does with the signal it is given. None of it changes the signal itself.

| Step | Description |
|---|---|
| History | Every sample is kept in a record of recent signal, sized by HistorySize, from which a paused view is redrawn. The record is not written while the display is paused, and is cleared when it resumes. |
| Decimation | Each channel's sweep is divided into columns, as many as the widest monitor has pixels across, each keeping the minimum and maximum of the samples it covers. At short timebases, where a sweep spans fewer samples than that, a column holds a single sample. |
| Drawing | Columns are combined to one per pixel of plot width, again as minimum and maximum, and each pixel column is drawn as a span between them. Which columns a pixel combines is counted from the start of the sweep, not the edge of the screen, and a paused view pans a whole pixel at a time, so panning never regroups them, and a pixel, and a cursor reading it, keeps its value. Each pixel's span reaches to its neighbor's so that steep steps stay joined. Where there are fewer columns than pixels, the samples are interpolated into a line. The traces are drawn into an image, and while the display is live, only the columns the sweep crossed since the last frame are redrawn. The hovered or expanded channel's outline is drawn over the image every frame. |
| Fast sweeps | When a sweep lasts 10 refreshes of the display or fewer (timebases of 100 ms or less on a 100 Hz display, about 167 ms at 60 Hz), each frame shows the last whole sweep rather than the one in progress. Drawn in so few steps, a sweep would read as jumps rather than motion, and at the fastest it would alias against the frame rate. |

## Extending the viewer

A package can extend this viewer by deriving from [WaveformScopeVisualizerBase](xref:OpenEphys.EphysVisualization.Design.WaveformScopeVisualizerBase), which provides the window, the plot and the control panel, while the package supplies the signal and anything drawn beside the plot. Its API documentation describes each member. The [bonsai-onix1](https://github.com/open-ephys/bonsai-onix1) repository extends it with scopes for Neuropixels probes. Each shows a probe beside the plot, orders and groups the channels by where they lie on the probe, bounds the range, and adds its own controls and an event view.
