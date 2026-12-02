using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace BrewHaven.WinForms.Controls.Dashboard;

/// <summary>
/// Top Menu row: rank, thumbnail (MenuItems.ImagePath, or a coloured circle with the item's initial when there is no
/// image), item name, revenue, and "320 sold" on the right.
/// </summary>
public sealed class TopMenuListItem : Control
{
    private static readonly Color[] InitialColors = [Ui.CoffeeBrown, Ui.CocoaBrown, Ui.WarmSand, Ui.DarkChocolate];

    private Image? thumbnail;
    private string itemName = "";
    private string detail = "";
    private int sold;
    private int rank;
    private bool showDivider = true;

    public TopMenuListItem()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        Height = 60; Dock = DockStyle.Top; BackColor = Color.White; TabStop = false;
    }

    public TopMenuListItem(TopMenuEntry entry, int rank) : this()
    {
        itemName = entry.ItemName; sold = entry.QuantitySold; this.rank = rank;
        detail = Fmt.Peso2(entry.Revenue) + " sales";
        thumbnail = CoffeeArt.LoadUnlocked(entry.ImagePath);
    }

    [Category("Appearance"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)] public string ItemName { get => itemName; set { itemName = value ?? ""; Invalidate(); } }
    [Category("Appearance"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)] public string Detail { get => detail; set { detail = value ?? ""; Invalidate(); } }
    [Category("Appearance"), DefaultValue(0)] public int Sold { get => sold; set { sold = value; Invalidate(); } }
    [Category("Appearance"), DefaultValue(0)] public int Rank { get => rank; set { rank = value; Invalidate(); } }
    [Category("Appearance"), DefaultValue(true)] public bool ShowDivider { get => showDivider; set { showDivider = value; Invalidate(); } }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Ui.EffectiveBack(this));
        g.SmoothingMode = SmoothingMode.AntiAlias;

        int x = 0;
        if (rank > 0)
        {
            TextRenderer.DrawText(g, rank.ToString(), Ui.BodyBold, new Rectangle(0, 0, 18, Height), Ui.WarmSand,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            x = 26;
        }

        var thumb = new Rectangle(x, (Height - 42) / 2, 42, 42);
        if (thumbnail is not null)
        {
            using var clip = Ui.RoundRect(thumb, 10);
            g.SetClip(clip);
            float scale = Math.Max(thumb.Width / (float)thumbnail.Width, thumb.Height / (float)thumbnail.Height);
            int w = (int)(thumbnail.Width * scale), h = (int)(thumbnail.Height * scale);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.DrawImage(thumbnail, new Rectangle(thumb.X + (thumb.Width - w) / 2, thumb.Y + (thumb.Height - h) / 2, w, h));
            g.ResetClip();
        }
        else
        {
            Color color = InitialColors[Math.Abs(StableHash(itemName)) % InitialColors.Length];
            using (var b = new SolidBrush(color)) g.FillEllipse(b, thumb);
            string initial = itemName.Length > 0 ? char.ToUpperInvariant(itemName[0]).ToString() : "?";
            TextRenderer.DrawText(g, initial, Ui.SubHeading, thumb, Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }

        string soldText = $"{sold:N0} sold";
        Size soldSize = TextRenderer.MeasureText(g, soldText, Ui.BodyBold, Size.Empty, TextFormatFlags.NoPadding);
        int textLeft = thumb.Right + 12, textWidth = Math.Max(10, Width - textLeft - soldSize.Width - 12);
        const TextFormatFlags oneLine = TextFormatFlags.Left | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter;
        TextRenderer.DrawText(g, itemName, Ui.BodyMedium, new Rectangle(textLeft, Height / 2 - 19, textWidth, 20), Ui.Espresso, oneLine);
        TextRenderer.DrawText(g, detail, Ui.Small, new Rectangle(textLeft, Height / 2 + 1, textWidth, 18), Ui.Muted, oneLine);
        TextRenderer.DrawText(g, soldText, Ui.BodyBold, new Rectangle(Width - soldSize.Width - 2, 0, soldSize.Width + 2, Height), Ui.CoffeeBrown,
            TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
        if (showDivider) { using var p = new Pen(Ui.Cream); g.DrawLine(p, textLeft, Height - 1, Width, Height - 1); }
    }

    /// <summary>string.GetHashCode is randomized per run; this keeps an item's colour the same every time.</summary>
    private static int StableHash(string s)
    {
        unchecked { int h = 17; foreach (char c in s) h = h * 31 + c; return h == int.MinValue ? 0 : h; }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) { thumbnail?.Dispose(); thumbnail = null; }
        base.Dispose(disposing);
    }
}
