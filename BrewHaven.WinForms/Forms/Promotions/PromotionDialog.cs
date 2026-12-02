using System.Data;

namespace BrewHaven.WinForms.Forms.Promotions;

/// <summary>Pop-up for creating ("Save") and editing ("Update") a promotion.</summary>
public partial class PromotionDialog : Form
{
    private readonly PromotionService service = new();
    private readonly int? promotionId;
    private int? loadedBranchId;

    public PromotionDialog() : this(null) { }

    public PromotionDialog(int? promotionId)
    {
        InitializeComponent();
        this.promotionId = promotionId;
        bool editing = promotionId.HasValue;
        Text = editing ? "Edit Promotion" : "Create Promotion";
        lblTitle.Text = editing ? "Edit promotion" : "New promotion";
        btnSave.Text = editing ? "Update" : "Save";
        cboStatus.SelectedIndex = 0;
        cboDiscountType.SelectedIndex = 0;
        dtpStart.Value = DateTime.Today; dtpEnd.Value = DateTime.Today.AddMonths(1);
    }

    private void PromotionDialog_Load(object sender, EventArgs e)
    {
        FontHelper.ApplyToAll(this);
        bool ok = (promotionId is null || LoadRecord(promotionId.Value)) && LoadBranches();
        if (!ok) DialogHelper.CancelAfterLoad(this); else txtName.Focus();
    }

    private bool LoadRecord(int id)
    {
        try
        {
            Promotion? p = service.Get(id);
            if (p is null)
            {
                MessageBox.Show("This promotion no longer exists.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
            txtName.Text = p.PromotionName;
            txtDescription.Text = (p.Description ?? "").ReplaceLineEndings("\r\n");
            cboDiscountType.SelectedIndex = p.DiscountType == "Fixed" ? 1 : 0;
            numDiscountValue.Value = Math.Clamp(p.DiscountValue ?? p.DiscountPercent, numDiscountValue.Minimum, numDiscountValue.Maximum);
            numPoints.Value = Math.Clamp(p.PointsRequired ?? 0, 0, (int)numPoints.Maximum);
            dtpStart.Value = p.StartDate; dtpEnd.Value = p.EndDate;
            loadedBranchId = p.BranchId;
            cboStatus.SelectedIndex = p.IsActive ? 0 : 1;
            return true;
        }
        catch (Exception ex) { DialogHelper.ShowError("Could not load the promotion.", ex); return false; }
    }

    private bool LoadBranches()
    {
        try
        {
            DataTable branches = service.GetBranchOptions(loadedBranchId);
            DataRow all = branches.NewRow(); all["BranchId"] = 0; all["BranchName"] = "All branches";
            branches.Rows.InsertAt(all, 0);
            cboBranch.DisplayMember = "BranchName"; cboBranch.ValueMember = "BranchId"; cboBranch.DataSource = branches;
            cboBranch.SelectedValue = loadedBranchId ?? 0;
            return true;
        }
        catch (Exception ex) { DialogHelper.ShowError("Could not load branches.", ex); return false; }
    }

    private bool ValidateInputs()
    {
        string name = txtName.Text.Trim();
        bool percentage = cboDiscountType.SelectedIndex == 0;
        if (name.Length == 0) return DialogHelper.Invalid("Promo name is required.", txtName);
        if (numDiscountValue.Value <= 0) return DialogHelper.Invalid("Discount value must be more than 0.", numDiscountValue);
        if (percentage && numDiscountValue.Value > 100) return DialogHelper.Invalid("A percentage discount can't be more than 100%.", numDiscountValue);
        if (dtpEnd.Value.Date < dtpStart.Value.Date) return DialogHelper.Invalid("End date must be on or after the start date.", dtpEnd);
        if (cboBranch.SelectedValue is null) return DialogHelper.Invalid("Select the applicable branch.", cboBranch);
        try
        {
            if (service.NameExists(name, promotionId ?? 0)) return DialogHelper.Invalid($"A promotion named \"{name}\" already exists.", txtName);
        }
        catch (Exception ex) { DialogHelper.ShowError("Could not check for duplicates.", ex); return false; }
        return true;
    }

    private void BtnSave_Click(object sender, EventArgs e)
    {
        if (!ValidateInputs()) return;   // dialog stays open
        int branchId = Convert.ToInt32(cboBranch.SelectedValue);
        string description = txtDescription.Text.Trim();
        try
        {
            var promotion = new Promotion
            {
                PromotionId = promotionId ?? 0,
                PromotionName = txtName.Text.Trim(),
                Description = description.Length > 0 ? description : null,
                DiscountType = cboDiscountType.SelectedIndex == 0 ? "Percentage" : "Fixed",
                DiscountValue = numDiscountValue.Value,
                PointsRequired = numPoints.Value > 0 ? (int)numPoints.Value : null,
                StartDate = dtpStart.Value.Date,
                EndDate = dtpEnd.Value.Date,
                BranchId = branchId == 0 ? null : branchId,
                IsActive = cboStatus.SelectedIndex == 0,
            };
            if (!service.Save(promotion))
            { MessageBox.Show("Nothing was saved: the promotion no longer exists.", "Not Saved", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex) { DialogHelper.ShowError("Could not save the promotion.", ex); }
    }
}
