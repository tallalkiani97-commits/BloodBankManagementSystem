namespace BloodBank
{
    partial class DonorForm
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
            this.grpInput = new System.Windows.Forms.GroupBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblGender = new System.Windows.Forms.Label();
            this.cmbGender = new System.Windows.Forms.ComboBox();
            this.lblDOB = new System.Windows.Forms.Label();
            this.dtpDOB = new System.Windows.Forms.DateTimePicker();
            this.lblBloodGroup = new System.Windows.Forms.Label();
            this.cmbBloodGroup = new System.Windows.Forms.ComboBox();
            this.lblCNIC = new System.Windows.Forms.Label();
            this.txtCNIC = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblCity = new System.Windows.Forms.Label();
            this.cmbCity = new System.Windows.Forms.ComboBox();
            this.lblWeight = new System.Windows.Forms.Label();
            this.txtWeight = new System.Windows.Forms.TextBox();
            this.chkEligible = new System.Windows.Forms.CheckBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.dgvDonors = new System.Windows.Forms.DataGridView();
            this.grpInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDonors)).BeginInit();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.Text = "Donor Management";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.DarkRed;
            this.lblTitle.Location = new System.Drawing.Point(20, 10);
            this.lblTitle.Size = new System.Drawing.Size(400, 35);

            // grpInput
            this.grpInput.Text = "Donor Information";
            this.grpInput.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpInput.Location = new System.Drawing.Point(20, 55);
            this.grpInput.Size = new System.Drawing.Size(1050, 180);

            // lblName
            this.lblName.Text = "Full Name:";
            this.lblName.Location = new System.Drawing.Point(15, 30);
            this.lblName.Size = new System.Drawing.Size(90, 25);

            // txtName
            this.txtName.Location = new System.Drawing.Point(120, 27);
            this.txtName.Size = new System.Drawing.Size(200, 25);

            // lblGender
            this.lblGender.Text = "Gender:";
            this.lblGender.Location = new System.Drawing.Point(15, 70);
            this.lblGender.Size = new System.Drawing.Size(90, 25);

            // cmbGender
            this.cmbGender.Location = new System.Drawing.Point(120, 67);
            this.cmbGender.Size = new System.Drawing.Size(200, 25);
            this.cmbGender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGender.Items.AddRange(new object[] { "Male", "Female" });

            // lblDOB
            this.lblDOB.Text = "Date of Birth:";
            this.lblDOB.Location = new System.Drawing.Point(15, 110);
            this.lblDOB.Size = new System.Drawing.Size(100, 25);

            // dtpDOB
            this.dtpDOB.Location = new System.Drawing.Point(120, 107);
            this.dtpDOB.Size = new System.Drawing.Size(200, 25);
            this.dtpDOB.Format = System.Windows.Forms.DateTimePickerFormat.Short;

            // lblBloodGroup
            this.lblBloodGroup.Text = "Blood Group:";
            this.lblBloodGroup.Location = new System.Drawing.Point(15, 150);
            this.lblBloodGroup.Size = new System.Drawing.Size(100, 25);

            // cmbBloodGroup
            this.cmbBloodGroup.Location = new System.Drawing.Point(120, 147);
            this.cmbBloodGroup.Size = new System.Drawing.Size(200, 25);
            this.cmbBloodGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBloodGroup.Items.AddRange(new object[] { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" });

            // lblCNIC
            this.lblCNIC.Text = "CNIC:";
            this.lblCNIC.Location = new System.Drawing.Point(350, 30);
            this.lblCNIC.Size = new System.Drawing.Size(90, 25);

            // txtCNIC
            this.txtCNIC.Location = new System.Drawing.Point(470, 27);
            this.txtCNIC.Size = new System.Drawing.Size(200, 25);

            // lblPhone
            this.lblPhone.Text = "Phone:";
            this.lblPhone.Location = new System.Drawing.Point(350, 70);
            this.lblPhone.Size = new System.Drawing.Size(90, 25);

            // txtPhone
            this.txtPhone.Location = new System.Drawing.Point(470, 67);
            this.txtPhone.Size = new System.Drawing.Size(200, 25);

            // lblEmail
            this.lblEmail.Text = "Email:";
            this.lblEmail.Location = new System.Drawing.Point(350, 110);
            this.lblEmail.Size = new System.Drawing.Size(90, 25);

            // txtEmail
            this.txtEmail.Location = new System.Drawing.Point(470, 107);
            this.txtEmail.Size = new System.Drawing.Size(200, 25);

            // lblCity
            this.lblCity.Text = "City:";
            this.lblCity.Location = new System.Drawing.Point(350, 150);
            this.lblCity.Size = new System.Drawing.Size(90, 25);

            // cmbCity
            this.cmbCity.Location = new System.Drawing.Point(470, 147);
            this.cmbCity.Size = new System.Drawing.Size(200, 25);
            this.cmbCity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            // lblWeight
            this.lblWeight.Text = "Weight (kg):";
            this.lblWeight.Location = new System.Drawing.Point(700, 30);
            this.lblWeight.Size = new System.Drawing.Size(90, 25);

            // txtWeight
            this.txtWeight.Location = new System.Drawing.Point(820, 27);
            this.txtWeight.Size = new System.Drawing.Size(120, 25);

            // chkEligible
            this.chkEligible.Text = "Eligible";
            this.chkEligible.Location = new System.Drawing.Point(820, 67);
            this.chkEligible.Size = new System.Drawing.Size(100, 25);
            this.chkEligible.Checked = true;

            // btnAdd
            this.btnAdd.Text = "Add Donor";
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAdd.BackColor = System.Drawing.Color.SteelBlue;
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Location = new System.Drawing.Point(700, 110);
            this.btnAdd.Size = new System.Drawing.Size(110, 35);
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            // btnUpdate
            this.btnUpdate.Text = "Update";
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnUpdate.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.Location = new System.Drawing.Point(820, 110);
            this.btnUpdate.Size = new System.Drawing.Size(110, 35);
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

            // btnDelete
            this.btnDelete.Text = "Delete";
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDelete.BackColor = System.Drawing.Color.Crimson;
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Location = new System.Drawing.Point(930, 110);
            this.btnDelete.Size = new System.Drawing.Size(110, 35);
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            // btnClear
            this.btnClear.Text = "Clear";
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClear.BackColor = System.Drawing.Color.DimGray;
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Location = new System.Drawing.Point(700, 150);
            this.btnClear.Size = new System.Drawing.Size(110, 35);
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            // lblSearch
            this.lblSearch.Text = "Search (Name/CNIC/Phone):";
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSearch.Location = new System.Drawing.Point(20, 250);
            this.lblSearch.Size = new System.Drawing.Size(200, 25);

            // txtSearch
            this.txtSearch.Location = new System.Drawing.Point(220, 247);
            this.txtSearch.Size = new System.Drawing.Size(280, 25);

            // btnSearch
            this.btnSearch.Text = "Search";
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSearch.BackColor = System.Drawing.Color.DarkOrange;
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Location = new System.Drawing.Point(510, 245);
            this.btnSearch.Size = new System.Drawing.Size(90, 32);
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            // btnRefresh
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.BackColor = System.Drawing.Color.SlateGray;
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Location = new System.Drawing.Point(610, 245);
            this.btnRefresh.Size = new System.Drawing.Size(90, 32);
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            // dgvDonors
            this.dgvDonors.Location = new System.Drawing.Point(20, 290);
            this.dgvDonors.Size = new System.Drawing.Size(1050, 320);
            this.dgvDonors.ReadOnly = true;
            this.dgvDonors.AllowUserToAddRows = false;
            this.dgvDonors.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDonors.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDonors.BackgroundColor = System.Drawing.Color.White;
            this.dgvDonors.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDonors_CellClick);

            // Add controls to GroupBox
            this.grpInput.Controls.Add(this.lblName);
            this.grpInput.Controls.Add(this.txtName);
            this.grpInput.Controls.Add(this.lblGender);
            this.grpInput.Controls.Add(this.cmbGender);
            this.grpInput.Controls.Add(this.lblDOB);
            this.grpInput.Controls.Add(this.dtpDOB);
            this.grpInput.Controls.Add(this.lblBloodGroup);
            this.grpInput.Controls.Add(this.cmbBloodGroup);
            this.grpInput.Controls.Add(this.lblCNIC);
            this.grpInput.Controls.Add(this.txtCNIC);
            this.grpInput.Controls.Add(this.lblPhone);
            this.grpInput.Controls.Add(this.txtPhone);
            this.grpInput.Controls.Add(this.lblEmail);
            this.grpInput.Controls.Add(this.txtEmail);
            this.grpInput.Controls.Add(this.lblCity);
            this.grpInput.Controls.Add(this.cmbCity);
            this.grpInput.Controls.Add(this.lblWeight);
            this.grpInput.Controls.Add(this.txtWeight);
            this.grpInput.Controls.Add(this.chkEligible);
            this.grpInput.Controls.Add(this.btnAdd);
            this.grpInput.Controls.Add(this.btnUpdate);
            this.grpInput.Controls.Add(this.btnDelete);
            this.grpInput.Controls.Add(this.btnClear);

            // DonorForm
            this.Text = "Donor Management";
            this.ClientSize = new System.Drawing.Size(1090, 630);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Load += new System.EventHandler(this.DonorForm_Load);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.grpInput);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.dgvDonors);

            this.grpInput.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDonors)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grpInput;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.ComboBox cmbGender;
        private System.Windows.Forms.Label lblDOB;
        private System.Windows.Forms.DateTimePicker dtpDOB;
        private System.Windows.Forms.Label lblBloodGroup;
        private System.Windows.Forms.ComboBox cmbBloodGroup;
        private System.Windows.Forms.Label lblCNIC;
        private System.Windows.Forms.TextBox txtCNIC;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblCity;
        private System.Windows.Forms.ComboBox cmbCity;
        private System.Windows.Forms.Label lblWeight;
        private System.Windows.Forms.TextBox txtWeight;
        private System.Windows.Forms.CheckBox chkEligible;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView dgvDonors;
    }
}