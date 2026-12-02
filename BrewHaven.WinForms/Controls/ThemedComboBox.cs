using System.Drawing;

namespace BrewHaven.WinForms.Controls;

/// <summary>
/// Drop-down list styled like the rest of the app (Ivory, Espresso text, light-brown highlight). Place it inside an
/// <see cref="InputPanel"/>; its own square border is clipped away so only the rounded host border shows.
/// </summary>
public sealed class ThemedComboBox : ComboBox
{
    public ThemedComboBox()
    {
        DropDownStyle = ComboBoxStyle.DropDownList;
        FlatStyle = FlatStyle.Flat;
        DrawMode = DrawMode.OwnerDrawFixed;
        ItemHeight = 24;
        BackColor = Ui.Surface; ForeColor = Ui.Text; Font = Ui.Body;
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        // Hide the flat ComboBox's 1px square border; the InputPanel draws the rounded one.
        if (Width > 2 && Height > 2) Region = new Region(new Rectangle(1, 1, Width - 2, Height - 2));
    }

    protected override void OnDrawItem(DrawItemEventArgs e)
    {
        bool edit = (e.State & DrawItemState.ComboBoxEdit) != 0;
        bool selected = !edit && (e.State & DrawItemState.Selected) != 0;
        using (var b = new SolidBrush(selected ? Ui.Selection : Ui.Surface)) e.Graphics.FillRectangle(b, e.Bounds);
        if (e.Index >= 0)
        {
            var r = new Rectangle(e.Bounds.X + (edit ? 2 : 8), e.Bounds.Y, e.Bounds.Width - 10, e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, GetItemText(Items[e.Index]), Font, r, Ui.Text,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
    }
}
