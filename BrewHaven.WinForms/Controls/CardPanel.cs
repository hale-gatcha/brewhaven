using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace BrewHaven.WinForms.Controls;

/// <summary>Ivory surface with rounded corners and a hairline border (cards, toolbars, grid frames).</summary>
public class CardPanel : Panel
{
    [Category("Appearance"), DefaultValue(12)]
    public int Radius { get; set; } = 12;

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color Fill { get; set; } = Ui.Surface;

    private bool highlighted;

    /// <summary>Darker border while a clickable card is hovered (see Dashboard.ClickableCards). Off for every other card.</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool Highlighted { get => highlighted; set { if (highlighted != value) { highlighted = value; Invalidate(); } } }

    public CardPanel()
    {
        BackColor = Ui.Surface;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
    }

    /// <summary>
    /// An AutoSize card docked to the top (e.g. a toolbar) grows and shrinks with its top-docked content, so a toolbar
    /// that wraps onto a second row is never cut off.
    /// </summary>
    protected override void OnLayout(LayoutEventArgs e)
    {
        base.OnLayout(e);
        if (!AutoSize || Dock != DockStyle.Top) return;
        int height = Padding.Vertical + Controls.Cast<Control>().Where(c => c.Visible && c.Dock == DockStyle.Top).Sum(c => c.Height);
        height = Math.Max(height, MinimumSize.Height);
        if (Height != height) Height = height;
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Ui.EffectiveBack(Parent));
        using var path = Ui.RoundRect(new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f), Radius);
        using var b = new SolidBrush(Fill); g.FillPath(b, path);
        using var p = new Pen(highlighted ? Ui.CocoaBrown : Ui.Border, highlighted ? 1.6f : 1f); g.DrawPath(p, path);
    }
}
