using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using QRCoder;

namespace AvaloniaDemo.Components.UI;

// QR code for a link or any text, drawn as shapes so it stays sharp at every size. Black on white
// in both themes: many scanners can't read a light code on a dark background.
// Usage: <ui:QrCode Value="https://shellui.dev" Size="160" />
public class QrCode : Control
{
    public static readonly StyledProperty<string?> ValueProperty =
        AvaloniaProperty.Register<QrCode, string?>(nameof(Value));

    public static readonly StyledProperty<double> SizeProperty =
        AvaloniaProperty.Register<QrCode, double>(nameof(Size), 160);

    public static readonly StyledProperty<QrErrorCorrection> ErrorCorrectionProperty =
        AvaloniaProperty.Register<QrCode, QrErrorCorrection>(nameof(ErrorCorrection), QrErrorCorrection.M);

    public static readonly StyledProperty<Color> DarkColorProperty =
        AvaloniaProperty.Register<QrCode, Color>(nameof(DarkColor), Colors.Black);

    public static readonly StyledProperty<Color> LightColorProperty =
        AvaloniaProperty.Register<QrCode, Color>(nameof(LightColor), Colors.White);

    // What screen readers say; Value when not set.
    public static readonly StyledProperty<string?> DescriptionProperty =
        AvaloniaProperty.Register<QrCode, string?>(nameof(Description));

    private bool[,]? _modules;

    static QrCode()
    {
        AffectsMeasure<QrCode>(SizeProperty);
        AffectsRender<QrCode>(DarkColorProperty, LightColorProperty);
        ValueProperty.Changed.AddClassHandler<QrCode>((code, _) => code.Encode());
        ErrorCorrectionProperty.Changed.AddClassHandler<QrCode>((code, _) => code.Encode());
        DescriptionProperty.Changed.AddClassHandler<QrCode>((code, _) => code.Describe());
    }

    public string? Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public double Size
    {
        get => GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    // How much of the code can be covered or damaged and still scan. More makes it denser.
    public QrErrorCorrection ErrorCorrection
    {
        get => GetValue(ErrorCorrectionProperty);
        set => SetValue(ErrorCorrectionProperty, value);
    }

    public Color DarkColor
    {
        get => GetValue(DarkColorProperty);
        set => SetValue(DarkColorProperty, value);
    }

    public Color LightColor
    {
        get => GetValue(LightColorProperty);
        set => SetValue(LightColorProperty, value);
    }

    public string? Description
    {
        get => GetValue(DescriptionProperty);
        set => SetValue(DescriptionProperty, value);
    }

    // False while Value is empty or too long for a QR code (about 2,900 characters at L); nothing is drawn then.
    public bool HasCode => _modules != null;

    public QrCode()
    {
        HorizontalAlignment = HorizontalAlignment.Left;
        VerticalAlignment = VerticalAlignment.Top;
    }

    protected override AutomationPeer OnCreateAutomationPeer() => new ImagePeer(this);

    private sealed class ImagePeer(QrCode owner) : ControlAutomationPeer(owner)
    {
        protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.Image;
    }

    private void Describe() => AutomationProperties.SetName(this, string.IsNullOrEmpty(Description) ? Value : Description);

    private void Encode()
    {
        _modules = QrMatrix.Create(Value, ErrorCorrection);
        Describe();
        InvalidateMeasure();
        InvalidateVisual();
    }

    protected override Size MeasureOverride(Size availableSize) => _modules == null ? default : new Size(Size, Size);

    public override void Render(DrawingContext context)
    {
        if (_modules is not { } modules) return;
        var size = Math.Min(Bounds.Width, Bounds.Height);
        context.DrawRectangle(new SolidColorBrush(LightColor), null, new Rect(0, 0, size, size), ShellTheme.RadiusMd, ShellTheme.RadiusMd);
        var dark = new SolidColorBrush(DarkColor);
        foreach (var (x, y, width, height) in QrMatrix.Runs(modules, size, TopLevel.GetTopLevel(this)?.RenderScaling ?? 1))
            context.FillRectangle(dark, new Rect(x, y, width, height));
    }
}

// The share of the code that can be missing: L 7%, M 15%, Q 25%, H 30%.
public enum QrErrorCorrection { L, M, Q, H }

internal static class QrMatrix
{
    // The modules, dark ones true, with the quiet zone scanners need around them.
    public static bool[,]? Create(string? value, QrErrorCorrection level)
    {
        if (string.IsNullOrEmpty(value)) return null;
        try
        {
            using var generator = new QRCodeGenerator();
            using var data = generator.CreateQrCode(value, level switch
            {
                QrErrorCorrection.L => QRCodeGenerator.ECCLevel.L,
                QrErrorCorrection.Q => QRCodeGenerator.ECCLevel.Q,
                QrErrorCorrection.H => QRCodeGenerator.ECCLevel.H,
                _ => QRCodeGenerator.ECCLevel.M
            });
            var rows = data.ModuleMatrix;
            var modules = new bool[rows.Count, rows.Count];
            for (var y = 0; y < rows.Count; y++)
                for (var x = 0; x < rows.Count; x++)
                    modules[x, y] = rows[y][x];
            return modules;
        }
        catch (QRCoder.Exceptions.DataTooLongException)
        {
            return null;
        }
    }

    // The dark modules as rectangles, joined along each row. Every module is a whole number of screen
    // pixels, so no seams show between them; what is left over goes around the code.
    public static IEnumerable<(double X, double Y, double Width, double Height)> Runs(bool[,] modules, double size, double scale)
    {
        if (scale <= 0) scale = 1;
        var count = modules.GetLength(0);
        var module = Math.Floor(size * scale / count) / scale;
        if (module <= 0) module = size / count;
        var offset = Math.Floor((size - module * count) / 2 * scale) / scale;
        for (var y = 0; y < count; y++)
        {
            for (var x = 0; x < count; x++)
            {
                if (!modules[x, y]) continue;
                var start = x;
                while (x + 1 < count && modules[x + 1, y]) x++;
                yield return (offset + start * module, offset + y * module, (x - start + 1) * module, module);
            }
        }
    }
}
