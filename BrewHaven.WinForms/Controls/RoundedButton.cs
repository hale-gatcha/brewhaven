using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace BrewHaven.WinForms.Controls;

/// <summary>Colour scheme of a <see cref="RoundedButton"/> (set in the designer's Properties window).</summary>
public enum ButtonVariant { Primary, Secondary, Danger, Ghost }

/// <summary>Flat button with rounded corners and hover/press states. Pick the look with <see cref="Variant"/>.</summary>
public class RoundedButton : Button
{
    private bool hover, pressed;
    private ButtonVariant variant = ButtonVariant.Primary;

    [Category("Appearance"), Description("Colour scheme: Primary (brown), Secondary (outlined), Danger (red outline) or Ghost (text only)."), DefaultValue(ButtonVariant.Primary)]
    public ButtonVariant Variant
    {
        get => variant;
        set { variant = value; ApplyVariant(); Invalidate(); }
    }

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] public Color BaseColor { get; set; }
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] public Color HoverColor { get; set; }
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] public Color PressColor { get; set; }
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] public Color TextColor { get; set; }
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] public Color BorderColor { get; set; } = Color.Empty;

    [Category("Appearance"), DefaultValue(8)]
    public int Radius { get; set; } = 8;

    public RoundedButton()
    {
        Font = Ui.BodyBold; Cursor = Cursors.Hand;
        FlatStyle = FlatStyle.Flat; FlatAppearance.BorderSize = 0;
        Size = new Size(110, 38); Margin = new Padding(0, 0, 8, 0); Padding = new Padding(14, 0, 14, 0);
        UseVisualStyleBackColor = false;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        ApplyVariant();
    }

    /// <summary>Code-built buttons (cards, chips): sizes the button to its text.</summary>
    public RoundedButton(string text) : this()
    {
        Text = text;
        Width = Math.Max(96, TextRenderer.MeasureText(text, Font).Width + 36);
    }

    private void ApplyVariant()
    {
        (BaseColor, HoverColor, PressColor, TextColor, BorderColor) = variant switch
        {
            ButtonVariant.Secondary => (Ui.Surface, Ui.AccentSoft, Ui.Selection, Ui.Primary, Ui.Border),
            ButtonVariant.Danger => (Ui.Surface, Ui.TintDanger, Ui.TintDanger, Ui.Danger, ColorTranslator.FromHtml("#EBC3B8")),
            ButtonVariant.Ghost => (Color.Transparent, Ui.AccentSoft, Ui.Selection, Ui.Muted, Color.Empty),
            _ => (Ui.Primary, Ui.PrimaryHover, Ui.PrimaryPress, Color.White, Color.Empty),
        };
    }

    protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hover = false; pressed = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { pressed = true; Invalidate(); base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { pressed = false; Invalidate(); base.OnMouseUp(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Ui.EffectiveBack(Parent));
        var fill = pressed ? PressColor : hover ? HoverColor : BaseColor;
        // Disabled: Primary stays dark brown (text is dimmed instead); the light variants get a soft wash.
        if (!Enabled) fill = variant == ButtonVariant.Primary ? Ui.Primary : ControlPaint.Light(fill.A == 0 ? Ui.Background : fill);
        var rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
        using var path = Ui.RoundRect(rect, Radius);
        if (fill.A > 0) { using var b = new SolidBrush(fill); g.FillPath(b, path); }
        if (!BorderColor.IsEmpty) { using var p = new Pen(BorderColor); g.DrawPath(p, path); }
        if (Focused && ShowFocusCues) { using var p = new Pen(Ui.Accent, 2f); g.DrawPath(p, path); }
        DrawContent(g);
    }

    /// <summary>Label colour while disabled: a dimmed light tone on the dark Primary fill, muted brown elsewhere.</summary>
    protected Color DisabledTextColor => variant == ButtonVariant.Primary ? Ui.WarmSand : Ui.Muted;

    /// <summary>Draws the label. Overridden by subclasses for custom content (never mutate Text while painting).</summary>
    protected virtual void DrawContent(Graphics g) =>
        TextRenderer.DrawText(g, Text, Font, ClientRectangle, Enabled ? TextColor : DisabledTextColor,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
}
