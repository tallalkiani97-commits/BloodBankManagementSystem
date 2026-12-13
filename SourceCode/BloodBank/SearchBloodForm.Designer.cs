namespace BloodBank
{
    partial class SearchBloodForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblAllInventory = new System.Windows.Forms.Label();
            this.dgvAllInventory = new System.Windows.Forms.DataGridView();
            this.grpSearch = new System.Windows.Forms.GroupBox();
            this.lblCity = new System.Windows.Forms.Label();
            this.cmbCity = new System.Windows.Forms.ComboBox();
            this.lblBloodGroup = new System.Windows.Forms.Label();
            this.cmbBloodGroup = new System.Windows.Forms.ComboBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lblSummary = new System.Windows.Forms.Label();
            this.dgvSummary = new System.Windows.Forms.DataGridView();
            this.lblDetails = new System.Windows.Forms.Label();
            this.dgvDetails = new System.Windows.Forms.DataGridView();

            ((System.ComponentModel.ISupportInitialize)(this.dgvAllInventory)).BeginInit();
            this.grpSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSummary)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetails)).BeginInit();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.Text = "Search Available Blood";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.DarkRed;
            this.lblTitle.Location = new System.Drawing.Point(20, 10);
            this.lblTitle.Size = new System.Drawing.Size(400, 35);

            // lblAllInventory (Title for Top Grid)
            this.lblAllInventory.Text = "1. Overall Blood Bank Inventory (All Groups)";
            this.lblAllInventory.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblAllInventory.Location = new System.Drawing.Point(20, 50);
            this.lblAllInventory.Size = new System.Drawing.Size(400, 25);

            // dgvAllInventory (Top Grid)
            this.dgvAllInventory.Location = new System.Drawing.Point(20, 80);
            this.dgvAllInventory.Size = new System.Drawing.Size(1040, 150);
            this.dgvAllInventory.ReadOnly = true;
            this.dgvAllInventory.AllowUserToAddRows = false;
            this.dgvAllInventory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAllInventory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAllInventory.BackgroundColor = System.Drawing.Color.White;

            // grpSearch
            this.grpSearch.Text = "2. Search Specific Blood (City & Group)";
            this.grpSearch.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpSearch.Location = new System.Drawing.Point(20, 240);
            this.grpSearch.Size = new System.Drawing.Size(1040, 90);

            // lblCity
            this.lblCity.Text = "Select City:";
            this.lblCity.Location = new System.Drawing.Point(15, 35);
            this.lblCity.Size = new System.Drawing.Size(80, 25);
            this.lblCity.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);

            // cmbCity
            this.cmbCity.Location = new System.Drawing.Point(100, 32);
            this.cmbCity.Size = new System.Drawing.Size(200, 25);
            this.cmbCity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            // lblBloodGroup
            this.lblBloodGroup.Text = "Select Blood Group:";
            this.lblBloodGroup.Location = new System.Drawing.Point(330, 35);
            this.lblBloodGroup.Size = new System.Drawing.Size(120, 25);
            this.lblBloodGroup.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);

            // cmbBloodGroup
            this.cmbBloodGroup.Location = new System.Drawing.Point(450, 32);
            this.cmbBloodGroup.Size = new System.Drawing.Size(150, 25);
            this.cmbBloodGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBloodGroup.Items.AddRange(new object[] { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" });

            // btnSearch
            this.btnSearch.Text = "🔍 Search";
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSearch.BackColor = System.Drawing.Color.DarkOrange;
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Location = new System.Drawing.Point(650, 28);
            this.btnSearch.Size = new System.Drawing.Size(120, 35);
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            // btnClear
            this.btnClear.Text = "Clear Search";
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClear.BackColor = System.Drawing.Color.SlateGray;
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Location = new System.Drawing.Point(780, 28);
            this.btnClear.Size = new System.Drawing.Size(110, 35);
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            // lblSummary
            this.lblSummary.Text = "Search Result: Blood Bank Summary";
            this.lblSummary.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSummary.Location = new System.Drawing.Point(20, 340);
            this.lblSummary.Size = new System.Drawing.Size(400, 25);

            // dgvSummary
            this.dgvSummary.Location = new System.Drawing.Point(20, 370);
            this.dgvSummary.Size = new System.Drawing.Size(1040, 110);
            this.dgvSummary.ReadOnly = true;
            this.dgvSummary.AllowUserToAddRows = false;
            this.dgvSummary.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSummary.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSummary.BackgroundColor = System.Drawing.Color.White;

            // lblDetails
            this.lblDetails.Text = "Search Result: Individual Units Detail";
            this.lblDetails.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDetails.Location = new System.Drawing.Point(20, 490);
            this.lblDetails.Size = new System.Drawing.Size(400, 25);

            // dgvDetails
            this.dgvDetails.Location = new System.Drawing.Point(20, 520);
            this.dgvDetails.Size = new System.Drawing.Size(1040, 120);
            this.dgvDetails.ReadOnly = true;
            this.dgvDetails.AllowUserToAddRows = false;
            this.dgvDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDetails.BackgroundColor = System.Drawing.Color.White;

            // Add to GroupBox
            this.grpSearch.Controls.Add(this.lblCity);
            this.grpSearch.Controls.Add(this.cmbCity);
            this.grpSearch.Controls.Add(this.lblBloodGroup);
            this.grpSearch.Controls.Add(this.cmbBloodGroup);
            this.grpSearch.Controls.Add(this.btnSearch);
            this.grpSearch.Controls.Add(this.btnClear);

            // SearchBloodForm
            this.Text = "Search Available Blood";
            this.ClientSize = new System.Drawing.Size(1080, 660);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Load += new System.EventHandler(this.SearchBloodForm_Load);

            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblAllInventory);
            this.Controls.Add(this.dgvAllInventory);
            this.Controls.Add(this.grpSearch);
            this.Controls.Add(this.lblSummary);
            this.Controls.Add(this.dgvSummary);
            this.Controls.Add(this.lblDetails);
            this.Controls.Add(this.dgvDetails);

            ((System.ComponentModel.ISupportInitialize)(this.dgvAllInventory)).EndInit();
            this.grpSearch.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSummary)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetails)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblAllInventory;
        private System.Windows.Forms.DataGridView dgvAllInventory;
        private System.Windows.Forms.GroupBox grpSearch;
        private System.Windows.Forms.Label lblCity;
        private System.Windows.Forms.ComboBox cmbCity;
        private System.Windows.Forms.Label lblBloodGroup;
        private System.Windows.Forms.ComboBox cmbBloodGroup;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.DataGridView dgvSummary;
        private System.Windows.Forms.Label lblDetails;
        private System.Windows.Forms.DataGridView dgvDetails;
    }
}