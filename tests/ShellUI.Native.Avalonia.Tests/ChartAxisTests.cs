using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using AvaloniaDemo.Components.UI;
using Xunit;

namespace ShellUI.Native.Avalonia.Tests;

// The axis labels of a chart stay inside the area it is given, however long the first and last are.
public class ChartAxisTests
{
    private const double AreaWidth = 300;

    // 7 px per character, so the test doesn't depend on a font.
    private sealed class Recorder : IChartCanvas
    {
        public readonly List<(string Text, double Left, double Right)> Texts = new();
        public void Line(Point from, Point to, Color color, double width, bool dashed = false) { }
        public void Polyline(IReadOnlyList<Point> points, Color color, double width, bool closed = false) { }
        public void Polygon(IReadOnlyList<Point> points, Color color) { }
        public Size Measure(string text, double size, bool bold = false) => new(text.Length * 7, 14);
        public void Text(string text, Point at, double size, Color color, ChartAlign horizontal = ChartAlign.Start, ChartAlign vertical = ChartAlign.Start, bool bold = false)
        {
            var width = Measure(text, size).Width;
            var left = horizontal switch { ChartAlign.Center => at.X - width / 2, ChartAlign.End => at.X - width, _ => at.X };
            Texts.Add((text, left, left + width));
        }
    }

    private sealed class Probe : CartesianChart
    {
        protected override void DrawChart(IChartCanvas canvas, Rect area) { }
        public ChartFrame Axes(IChartCanvas canvas, bool bands, bool horizontal) =>
            DrawAxes(canvas, new Rect(0, 0, AreaWidth, 200), 0, 1_000_000, bands, horizontal);
    }

    [AvaloniaTheory]
    [InlineData(false, false, true)]
    [InlineData(true, false, true)]
    [InlineData(true, false, false)]
    [InlineData(false, false, false)]
    [InlineData(true, true, true)]
    public void Labels_stay_inside(bool bands, bool horizontal, bool showYAxis)
    {
        var chart = new Probe { Labels = new ChartLabels(new[] { "September contributions", "Oct", "November contributions" }), ShowYAxis = showYAxis };
        chart.Series.Add(new ChartSeries { Name = "Paid", Values = new ChartValues(new double[] { 250_000, 500_000, 1_000_000 }) });
        var canvas = new Recorder();
        var frame = chart.Axes(canvas, bands, horizontal);

        Assert.NotEmpty(canvas.Texts);
        Assert.All(canvas.Texts, text => Assert.True(text.Left >= 0 && text.Right <= AreaWidth, $"'{text.Text}' runs from {text.Left} to {text.Right}"));
        Assert.True(frame.Plot.Width > 20);
    }

    [AvaloniaFact]
    public void Short_labels_keep_the_plot_as_wide_as_before()
    {
        var chart = new Probe { Labels = new ChartLabels(new[] { "Jan", "Feb", "Mar" }), ShowYAxis = false };
        chart.Series.Add(new ChartSeries { Values = new ChartValues(new double[] { 1, 2, 3 }) });
        Assert.Equal(AreaWidth, chart.Axes(new Recorder(), bands: true, horizontal: false).Plot.Width);
    }
}
