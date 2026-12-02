namespace BrewHaven.WinForms.Controls;

/// <summary>
/// Display-only text box: can't be typed in, shows the normal arrow pointer and never shows the blinking text cursor.
/// Long text can still be scrolled (multiline) and selected / copied.
/// </summary>
public sealed class ReadOnlyTextBox : TextBox
{
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern bool HideCaret(IntPtr hWnd);

    private const int WM_SETFOCUS = 0x0007, WM_KEYDOWN = 0x0100, WM_KEYUP = 0x0101,
                      WM_MOUSEMOVE = 0x0200, WM_LBUTTONDOWN = 0x0201, WM_LBUTTONUP = 0x0202, WM_LBUTTONDBLCLK = 0x0203;

    public ReadOnlyTextBox()
    {
        ReadOnly = true;
        Cursor = Cursors.Default;
        BackColor = Ui.Ivory; ForeColor = Ui.Espresso;
    }

    protected override void WndProc(ref Message m)
    {
        base.WndProc(ref m);
        // Windows re-shows the caret when the box gets focus or is clicked / navigated; hide it right after.
        if (m.Msg is WM_SETFOCUS or WM_KEYDOWN or WM_KEYUP or WM_MOUSEMOVE or WM_LBUTTONDOWN or WM_LBUTTONUP or WM_LBUTTONDBLCLK
            && IsHandleCreated && Focused)
            HideCaret(Handle);
    }
}
