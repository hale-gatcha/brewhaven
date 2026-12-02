using System.Drawing;

namespace BrewHaven.WinForms.Controls.Dashboard;

/// <summary>
/// Makes an existing summary card (a <see cref="CardPanel"/> with labels inside, as on the Manager's Customer Feedback page)
/// behave like a clickable KPI: hand cursor on the card and everything in it, a darker border while hovered, a
/// "View details →" tooltip, and one click handler wherever you click inside the card.
/// </summary>
public static class ClickableCards
{
    public static void Attach(CardPanel card, string hint, Action onClick)
    {
        var tip = new ToolTip { InitialDelay = 300 };
        card.Disposed += (_, _) => tip.Dispose();

        void Hook(Control c)
        {
            c.Cursor = Cursors.Hand;
            tip.SetToolTip(c, hint + "  →");
            c.Click += (_, _) => onClick();
            c.MouseEnter += (_, _) => card.Highlighted = true;
            c.MouseLeave += (_, _) => card.BeginInvoke(() =>
            {
                // Leaving a child label for the card itself is not leaving the card.
                if (!card.IsDisposed) card.Highlighted = card.ClientRectangle.Contains(card.PointToClient(Cursor.Position));
            });
            foreach (Control child in c.Controls) Hook(child);
        }
        Hook(card);
    }
}
