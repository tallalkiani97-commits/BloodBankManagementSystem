namespace BloodBank
{
    partial class BloodRequestForm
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
            this.grpRequest = new System.Windows.Forms.GroupBox();
            this.lblPatient = new System.Windows.Forms.Label();
            this.cmbPatient = new System.Windows.Forms.ComboBox();
            this.lblHospital = new System.Windows.Forms.Label();
            this.txtHospital = new System.Windows.Forms.TextBox();
            this.lblBank = new System.Windows.Forms.Label();
            this.cmbBank = new System.Windows.Forms.ComboBox();
            this.lblBG = new System.Windows.Forms.Label();
            this.cmbBloodGroup = new System.Windows.Forms.ComboBox();
            this.lblUnits = new System.Windows.Forms.Label();
            this.txtUnits = new System.Windows.Forms.TextBox();
            this.lblUrgency = new System.Windows.Forms.Label();
            this.cmbUrgency = new System.Windows.Forms.ComboBox();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnIssue = new System.Windows.Forms.Button();
            this.dgvRequests = new System.Windows.Forms.DataGridView();
            this.grpRequest.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRequests)).BeginInit();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.Text = "Blood Request Management";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.DarkRed;
            this.lblTitle.Location = new System.Drawing.Point(20, 10);
            this.lblTitle.Size = new System.Drawing.Size(400, 35);

            // grpRequest
            this.grpRequest.Text = "Make New Blood Request";
            this.grpRequest.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpRequest.Location = new System.Drawing.Point(20, 55);
            this.grpRequest.Size = new System.Drawing.Size(1040, 140);

            // lblPatient
            this.lblPatient.Text = "Select Patient:";
            this.lblPatient.Location = new System.Drawing.Point(15, 30);
            this.lblPatient.Size = new System.Drawing.Size(90, 25);
            this.lblPatient.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);

            // cmbPatient
            this.cmbPatient.Location = new System.Drawing.Point(110, 27);
            this.cmbPatient.Size = new System.Drawing.Size(220, 25);
            this.cmbPatient.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPatient.SelectedIndexChanged += new System.EventHandler(this.cmbPatient_SelectedIndexChanged);

            // lblHospital
            this.lblHospital.Text = "Hospital:";
            this.lblHospital.Location = new System.Drawing.Point(15, 80);
            this.lblHospital.Size = new System.Drawing.Size(90, 25);
            this.lblHospital.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);

            // txtHospital (ReadOnly)
            this.txtHospital.Location = new System.Drawing.Point(110, 77);
            this.txtHospital.Size = new System.Drawing.Size(220, 25);
            this.txtHospital.ReadOnly = true;
            this.txtHospital.BackColor = System.Drawing.Color.LightGray;

            // lblBank
            this.lblBank.Text = "Select Blood Bank:";
            this.lblBank.Location = new System.Drawing.Point(360, 30);
            this.lblBank.Size = new System.Drawing.Size(110, 25);
            this.lblBank.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);

            // cmbBank
            this.cmbBank.Location = new System.Drawing.Point(470, 27);
            this.cmbBank.Size = new System.Drawing.Size(200, 25);
            this.cmbBank.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            // lblBG
            this.lblBG.Text = "Blood Group:";
            this.lblBG.Location = new System.Drawing.Point(360, 80);
            this.lblBG.Size = new System.Drawing.Size(100, 25);
            this.lblBG.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);

            // cmbBloodGroup
            this.cmbBloodGroup.Location = new System.Drawing.Point(470, 77);
            this.cmbBloodGroup.Size = new System.Drawing.Size(200, 25);
            this.cmbBloodGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBloodGroup.Items.AddRange(new object[] { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" });

            // lblUnits
            this.lblUnits.Text = "Units Required:";
            this.lblUnits.Location = new System.Drawing.Point(700, 30);
            this.lblUnits.Size = new System.Drawing.Size(100, 25);
            this.lblUnits.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);

            // txtUnits
            this.txtUnits.Location = new System.Drawing.Point(810, 27);
            this.txtUnits.Size = new System.Drawing.Size(100, 25);

            // lblUrgency
            this.lblUrgency.Text = "Urgency:";
            this.lblUrgency.Location = new System.Drawing.Point(700, 80);
            this.lblUrgency.Size = new System.Drawing.Size(100, 25);
            this.lblUrgency.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);

            // cmbUrgency
            this.cmbUrgency.Location = new System.Drawing.Point(810, 77);
            this.cmbUrgency.Size = new System.Drawing.Size(100, 25);
            this.cmbUrgency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUrgency.Items.AddRange(new object[] { "Routine", "Urgent", "Emergency" });

            // btnSubmit
            this.btnSubmit.Text = "Submit Request";
            this.btnSubmit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSubmit.BackColor = System.Drawing.Color.SteelBlue;
            this.btnSubmit.ForeColor = System.Drawing.Color.White;
            this.btnSubmit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubmit.Location = new System.Drawing.Point(930, 25);
            this.btnSubmit.Size = new System.Drawing.Size(95, 35);
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);

            // btnClear
            this.btnClear.Text = "Clear";
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClear.BackColor = System.Drawing.Color.DimGray;
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Location = new System.Drawing.Point(930, 70);
            this.btnClear.Size = new System.Drawing.Size(95, 35);
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            // lblSearch
            this.lblSearch.Text = "Search (Patient/Status):";
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSearch.Location = new System.Drawing.Point(20, 215);
            this.lblSearch.Size = new System.Drawing.Size(150, 25);

            // txtSearch
            this.txtSearch.Location = new System.Drawing.Point(180, 212);
            this.txtSearch.Size = new System.Drawing.Size(200, 25);

            // btnSearch
            this.btnSearch.Text = "Search";
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSearch.BackColor = System.Drawing.Color.DarkOrange;
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Location = new System.Drawing.Point(390, 210);
            this.btnSearch.Size = new System.Drawing.Size(80, 28);
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            // btnRefresh
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.BackColor = System.Drawing.Color.SlateGray;
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Location = new System.Drawing.Point(480, 210);
            this.btnRefresh.Size = new System.Drawing.Size(80, 28);
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            // btnIssue (Fulfill Request)
            this.btnIssue.Text = "Fulfill (Issue Blood)";
            this.btnIssue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnIssue.BackColor = System.Drawing.Color.SeaGreen;
            this.btnIssue.ForeColor = System.Drawing.Color.White;
            this.btnIssue.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIssue.Location = new System.Drawing.Point(570, 210);
            this.btnIssue.Size = new System.Drawing.Size(150, 28);
            this.btnIssue.Click += new System.EventHandler(this.btnIssue_Click);

            // dgvRequests
            this.dgvRequests.Location = new System.Drawing.Point(20, 250);
            this.dgvRequests.Size = new System.Drawing.Size(1040, 330);
            this.dgvRequests.ReadOnly = true;
            this.dgvRequests.AllowUserToAddRows = false;
            this.dgvRequests.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRequests.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRequests.BackgroundColor = System.Drawing.Color.White;

            // YAHAN EVENT CONNECT KIYA GAYA HAI (Sab se zaroori change)
            this.dgvRequests.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRequests_CellClick);

            // Add to GroupBox
            this.grpRequest.Controls.Add(this.lblPatient);
            this.grpRequest.Controls.Add(this.cmbPatient);
            this.grpRequest.Controls.Add(this.lblHospital);
            this.grpRequest.Controls.Add(this.txtHospital);
            this.grpRequest.Controls.Add(this.lblBank);
            this.grpRequest.Controls.Add(this.cmbBank);
            this.grpRequest.Controls.Add(this.lblBG);
            this.grpRequest.Controls.Add(this.cmbBloodGroup);
            this.grpRequest.Controls.Add(this.lblUnits);
            this.grpRequest.Controls.Add(this.txtUnits);
            this.grpRequest.Controls.Add(this.lblUrgency);
            this.grpRequest.Controls.Add(this.cmbUrgency);
            this.grpRequest.Controls.Add(this.btnSubmit);
            this.grpRequest.Controls.Add(this.btnClear);

            // BloodRequestForm
            this.Text = "Blood Request Management";
            this.ClientSize = new System.Drawing.Size(1080, 600);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Load += new System.EventHandler(this.BloodRequestForm_Load);

            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.grpRequest);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnIssue);
            this.Controls.Add(this.dgvRequests);

            this.grpRequest.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRequests)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grpRequest;
        private System.Windows.Forms.Label lblPatient;
        private System.Windows.Forms.ComboBox cmbPatient;
        private System.Windows.Forms.Label lblHospital;
        private System.Windows.Forms.TextBox txtHospital;
        private System.Windows.Forms.Label lblBank;
        private System.Windows.Forms.ComboBox cmbBank;
        private System.Windows.Forms.Label lblBG;
        private System.Windows.Forms.ComboBox cmbBloodGroup;
        private System.Windows.Forms.Label lblUnits;
        private System.Windows.Forms.TextBox txtUnits;
        private System.Windows.Forms.Label lblUrgency;
        private System.Windows.Forms.ComboBox cmbUrgency;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnIssue;
        private System.Windows.Forms.DataGridView dgvRequests;
    }
}