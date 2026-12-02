using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace BrewHaven.WinForms.Controls.Dashboard;

/// <summary>
/// Double-buffered panel with rounded corners, a soft border and an optional horizontal gradient.
/// Base of the dashboard cards and panels. Child controls see <see cref="FillColor"/> as the background.
/// </summary>
public class RoundedPanel : Panel
{
    private int radius = 12;
    private Color fillColor = Color.White;
    private Color gradientEnd = Color.Empty;
    private Color borderColor = Ui.Border;
    private bool showBorder = true;

    public RoundedPanel()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint |
                 ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        DoubleBuffered = true;
        BackColor = fillColor;
    }

    [Category("Appearance"), DefaultValue(12)]
    public int Radius { get => radius; set { radius = Math.Max(0, value); Invalidate(); } }

    [Category("Appearance")]
    public Color FillColor { get => fillColor; set { fillColor = value; BackColor = value; Invalidate(); } }
    private bool ShouldSerializeFillColor() => fillColor != Color.White;
    private void ResetFillColor() => FillColor = Color.White;

    /// <summary>Second colour of a left-to-right gradient (Empty = solid <see cref="FillColor"/>).</summary>
    [Category("Appearance")]
    public Color GradientEnd { get => gradientEnd; set { gradientEnd = value; Invalidate(); } }
    private bool ShouldSerializeGradientEnd() => !gradientEnd.IsEmpty;
    private void ResetGradientEnd() => GradientEnd = Color.Empty;

    [Category("Appearance")]
    public Color BorderColor { get => borderColor; set { borderColor = value; Invalidate(); } }
    private bool ShouldSerializeBorderColor() => borderColor != Ui.Border;
    private void ResetBorderColor() => BorderColor = Ui.Border;

    [Category("Appearance"), DefaultValue(true)]
    public bool ShowBorder { get => showBorder; set { showBorder = value; Invalidate(); } }

    protected RectangleF CardBounds => new(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Ui.EffectiveBack(Parent));
        if (Width < 2 || Height < 2) return;
        using GraphicsPath path = Ui.RoundRect(CardBounds, radius);
        if (gradientEnd.IsEmpty)
        {
            using var b = new SolidBrush(fillColor); g.FillPath(b, path);
        }
        else
        {
            using var b = new LinearGradientBrush(new RectangleF(0, 0, Width, Height), fillColor, gradientEnd, LinearGradientMode.Horizontal);
            g.FillPath(b, path);
        }
        if (showBorder) { using var p = new Pen(borderColor); g.DrawPath(p, path); }
    }
}
