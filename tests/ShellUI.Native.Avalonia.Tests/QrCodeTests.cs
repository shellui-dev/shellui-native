using System;
using System.Linq;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Styling;
using AvaloniaDemo.Components.UI;
using QRCoder;
using Xunit;

namespace ShellUI.Native.Avalonia.Tests;

public class QrCodeTests
{
    // Reads the drawn picture back, module by module: a scanner sees the same thing.
    [AvaloniaTheory]
    [InlineData("https://shellui.dev", 160, QrErrorCorrection.M, false)]
    [InlineData("https://shellui.dev", 160, QrErrorCorrection.M, true)]
    [InlineData("https://github.com/shellui-dev/shellui-native", 200, QrErrorCorrection.H, false)]
    public void Draws_every_module(string value, double size, QrErrorCorrection level, bool dark)
    {
        var code = new QrCode { Value = value, Size = size, ErrorCorrection = level };
        var window = Ui.Show(new StackPanel { Children = { code } }, dark ? ThemeVariant.Dark : ThemeVariant.Light);
        var pixels = Luminance(window);

        using var generator = new QRCodeGenerator();
        using var data = generator.CreateQrCode(value, Enum.Parse<QRCodeGenerator.ECCLevel>(level.ToString()));
        var expected = data.ModuleMatrix;
        var module = Math.Floor(size / expected.Count);
        var offset = Math.Floor((size - module * expected.Count) / 2);
        var origin = code.TranslatePoint(default, window)!.Value;
        for (var y = 0; y < expected.Count; y++)
            for (var x = 0; x < expected.Count; x++)
            {
                var light = pixels((int)(origin.X + offset + (x + 0.5) * module), (int)(origin.Y + offset + (y + 0.5) * module)) > 128;
                Assert.True(light != expected[y][x], $"module {x},{y}");
            }
    }

    [AvaloniaFact]
    public void Has_no_code_without_text_or_with_too_much()
    {
        var code = new QrCode();
        Assert.False(code.HasCode);
        code.Value = new string('x', 5000);
        Assert.False(code.HasCode);
        code.Value = "short";
        Assert.True(code.HasCode);
    }

    [AvaloniaFact]
    public void Is_an_image_named_by_its_description_or_value()
    {
        var code = new QrCode { Value = "https://shellui.dev" };
        Ui.Show(code);
        var peer = ControlAutomationPeer.CreatePeerForElement(code);
        Assert.Equal(AutomationControlType.Image, peer.GetAutomationControlType());
        Assert.Equal("https://shellui.dev", peer.GetName());
        code.Description = "Our site";
        Assert.Equal("Our site", peer.GetName());
    }

    private static Func<int, int, int> Luminance(Window window)
    {
        var frame = window.CaptureRenderedFrame()!;
        var stride = frame.PixelSize.Width * 4;
        var bytes = new byte[stride * frame.PixelSize.Height];
        var pinned = GCHandle.Alloc(bytes, GCHandleType.Pinned);
        try { frame.CopyPixels(new PixelRect(frame.PixelSize), pinned.AddrOfPinnedObject(), bytes.Length, stride); }
        finally { pinned.Free(); }
        return (x, y) => bytes.Skip(y * stride + x * 4).Take(3).Sum(b => b) / 3;
    }
}
