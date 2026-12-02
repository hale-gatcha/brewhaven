using System.Drawing;

namespace BrewHaven.WinForms.Forms.Auth;

/// <summary>Log in screen: username and password for the shop in MasterCRM (the first active one). Opens the dashboard on success.</summary>
public partial class LoginForm : Form
{
    private readonly AuthService auth = new();
    private Tenant? shop;

    public LoginForm()
    {
        InitializeComponent();
    }

    private void LoginForm_Load(object sender, EventArgs e) => FontHelper.ApplyToAll(this);

    private void LoginForm_Shown(object sender, EventArgs e)
    {
        CenterStack();
        LoadShop();
        txtUsername.Focus();
    }

    private void PnlRight_Resize(object sender, EventArgs e) => CenterStack();

    /// <summary>Keeps the login fields vertically centred in the right panel.</summary>
    private void CenterStack() =>
        tlpStack.Location = new Point(pnlRight.Padding.Left, Math.Max(0, (pnlRight.ClientSize.Height - tlpStack.Height) / 2));

    /// <summary>Loads the shop from MasterCRM (the first active, not archived one). Returns null and shows why if there is none.</summary>
    private Tenant? LoadShop()
    {
        try
        {
            Cursor = Cursors.WaitCursor;
            shop = auth.GetShops().FirstOrDefault();
            if (shop is null)
            {
                string? archived = auth.GetArchivedShopName();
                if (archived is not null)
                    MessageBox.Show($"The shop \"{archived}\" has been archived, so none of its accounts can log in.\nContact the system administrator.",
                        "Shop Archived", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("No active shops are set up in MasterCRM.", "No shops", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Cannot connect to MasterCRM to load the shop.\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally { Cursor = Cursors.Default; }
        return shop;
    }

    private void BtnExit_Click(object sender, EventArgs e) => Close();

    private void BtnLogin_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
        { MessageBox.Show("Username and password are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        if ((shop ?? LoadShop()) is not Tenant current) return;   // retry if MasterCRM was unreachable at startup
        try
        {
            if (auth.Login(current, txtUsername.Text, txtPassword.Text) is null)
            { MessageBox.Show("Invalid username or password.", "Login failed", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            Hide();
            var dashboard = new DashboardForm();
            dashboard.FormClosed += (_, _) =>
            {
                if (dashboard.LoggedOut)
                {
                    // Back to a fresh login screen; the username stays filled in for convenience.
                    txtPassword.Clear();
                    Show(); Activate();
                    txtPassword.Focus();
                }
                else Close();   // dashboard closed with the window's X: exit the app
            };
            dashboard.Show();
        }
        catch (LoginBlockedException ex) { MessageBox.Show(ex.Message, "Login blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        catch (Exception ex) { MessageBox.Show($"Cannot connect to the database or log in.\n{ex.Message}", "Database / Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }
}
