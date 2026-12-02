using System.Drawing;
using System.Drawing.Drawing2D;

namespace BrewHaven.WinForms.Controls;

/// <summary>
/// Rounded border host for one input (TextBox, ThemedComboBox, NumericUpDown) docked inside it.
/// The border turns caramel while the input has focus; clicking the border focuses the input.
/// Read-only text boxes get an arrow pointer and no focus border, so they don't look typeable.
/// </summary>
public sealed class InputPanel : Panel
{
    private bool focused;

    public InputPanel()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        BackColor = Ui.Surface;
        Cursor = Cursors.IBeam;
    }

    private Control? Input => Controls.Count > 0 ? Controls[0] : null;

    private bool IsReadOnlyText => Input is TextBox { ReadOnly: true };

    protected override void OnControlAdded(ControlEventArgs e)
    {
        base.OnControlAdded(e);
        Control input = e.Control!;
        input.GotFocus += (_, _) => { if (!IsReadOnlyText) { focused = true; Invalidate(); } };
        input.LostFocus += (_, _) => { focused = false; Invalidate(); };
        if (input is TextBox tb) tb.BorderStyle = BorderStyle.None;
        if (input is NumericUpDown n) n.BorderStyle = BorderStyle.None;
        if (input is TextBox { ReadOnly: true } or ComboBox) Cursor = Cursors.Default;
    }

    protected override void OnClick(EventArgs e)
    {
        base.OnClick(e);
        if (!IsReadOnlyText) Input?.Focus();
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Ui.EffectiveBack(Parent));
        using var path = Ui.RoundRect(new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f), 7);
        using var b = new SolidBrush(BackColor); g.FillPath(b, path);
        using var p = new Pen(focused ? Ui.Accent : Ui.Border, focused ? 1.6f : 1f); g.DrawPath(p, path);
    }
}
