namespace BloodBank
{
    partial class AppointmentForm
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
            this.grpBook = new System.Windows.Forms.GroupBox();
            this.lblDonor = new System.Windows.Forms.Label();
            this.cmbDonor = new System.Windows.Forms.ComboBox();
            this.lblBank = new System.Windows.Forms.Label();
            this.cmbBank = new System.Windows.Forms.ComboBox();
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.lblTime = new System.Windows.Forms.Label();
            this.cmbTime = new System.Windows.Forms.ComboBox();
            this.btnBook = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.dgvAppts = new System.Windows.Forms.DataGridView();
            this.grpBook.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppts)).BeginInit();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.Text = "Appointment Management";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.DarkRed;
            this.lblTitle.Location = new System.Drawing.Point(20, 10);
            this.lblTitle.Size = new System.Drawing.Size(400, 35);

            // grpBook
            this.grpBook.Text = "Book / Cancel Appointment";
            this.grpBook.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpBook.Location = new System.Drawing.Point(20, 55);
            this.grpBook.Size = new System.Drawing.Size(950, 130);

            // lblDonor
            this.lblDonor.Text = "Select Donor:";
            this.lblDonor.Location = new System.Drawing.Point(15, 30);
            this.lblDonor.Size = new System.Drawing.Size(100, 25);
            this.lblDonor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);

            // cmbDonor
            this.cmbDonor.Location = new System.Drawing.Point(120, 27);
            this.cmbDonor.Size = new System.Drawing.Size(200, 25);
            this.cmbDonor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            // lblBank
            this.lblBank.Text = "Select Blood Bank:";
            this.lblBank.Location = new System.Drawing.Point(15, 70);
            this.lblBank.Size = new System.Drawing.Size(110, 25);
            this.lblBank.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);

            // cmbBank
            this.cmbBank.Location = new System.Drawing.Point(120, 67);
            this.cmbBank.Size = new System.Drawing.Size(200, 25);
            this.cmbBank.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            // lblDate
            this.lblDate.Text = "Appointment Date:";
            this.lblDate.Location = new System.Drawing.Point(350, 30);
            this.lblDate.Size = new System.Drawing.Size(110, 25);
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);

            // dtpDate
            this.dtpDate.Location = new System.Drawing.Point(470, 27);
            this.dtpDate.Size = new System.Drawing.Size(150, 25);
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;

            // lblTime
            this.lblTime.Text = "Time Slot:";
            this.lblTime.Location = new System.Drawing.Point(350, 70);
            this.lblTime.Size = new System.Drawing.Size(110, 25);
            this.lblTime.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);

            // cmbTime
            this.cmbTime.Location = new System.Drawing.Point(470, 67);
            this.cmbTime.Size = new System.Drawing.Size(150, 25);
            this.cmbTime.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTime.Items.AddRange(new object[] { "09:00", "10:30", "12:00", "14:00", "16:30" });

            // btnBook
            this.btnBook.Text = "Book Appointment";
            this.btnBook.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnBook.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.btnBook.ForeColor = System.Drawing.Color.White;
            this.btnBook.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBook.Location = new System.Drawing.Point(650, 25);
            this.btnBook.Size = new System.Drawing.Size(150, 35);
            this.btnBook.Click += new System.EventHandler(this.btnBook_Click);

            // btnCancel
            this.btnCancel.Text = "Cancel Selected";
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCancel.BackColor = System.Drawing.Color.Crimson;
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Location = new System.Drawing.Point(650, 70);
            this.btnCancel.Size = new System.Drawing.Size(150, 35);
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // lblSearch
            this.lblSearch.Text = "Search (Donor Name):";
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSearch.Location = new System.Drawing.Point(20, 205);
            this.lblSearch.Size = new System.Drawing.Size(150, 25);

            // txtSearch
            this.txtSearch.Location = new System.Drawing.Point(170, 202);
            this.txtSearch.Size = new System.Drawing.Size(200, 25);

            // btnSearch
            this.btnSearch.Text = "Search";
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSearch.BackColor = System.Drawing.Color.DarkOrange;
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Location = new System.Drawing.Point(380, 200);
            this.btnSearch.Size = new System.Drawing.Size(80, 28);
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            // btnRefresh
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.BackColor = System.Drawing.Color.SlateGray;
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Location = new System.Drawing.Point(470, 200);
            this.btnRefresh.Size = new System.Drawing.Size(80, 28);
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            // dgvAppts
            this.dgvAppts.Location = new System.Drawing.Point(20, 240);
            this.dgvAppts.Size = new System.Drawing.Size(950, 340);
            this.dgvAppts.ReadOnly = true;
            this.dgvAppts.AllowUserToAddRows = false;
            this.dgvAppts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAppts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAppts.BackgroundColor = System.Drawing.Color.White;

            // Yahan Event Connect kiya gaya hai
            this.dgvAppts.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAppts_CellClick);

            // Add to GroupBox
            this.grpBook.Controls.Add(this.lblDonor);
            this.grpBook.Controls.Add(this.cmbDonor);
            this.grpBook.Controls.Add(this.lblBank);
            this.grpBook.Controls.Add(this.cmbBank);
            this.grpBook.Controls.Add(this.lblDate);
            this.grpBook.Controls.Add(this.dtpDate);
            this.grpBook.Controls.Add(this.lblTime);
            this.grpBook.Controls.Add(this.cmbTime);
            this.grpBook.Controls.Add(this.btnBook);
            this.grpBook.Controls.Add(this.btnCancel);

            // AppointmentForm
            this.Text = "Appointment Management";
            this.ClientSize = new System.Drawing.Size(990, 600);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Load += new System.EventHandler(this.AppointmentForm_Load);

            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.grpBook);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.dgvAppts);

            this.grpBook.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppts)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grpBook;
        private System.Windows.Forms.Label lblDonor;
        private System.Windows.Forms.ComboBox cmbDonor;
        private System.Windows.Forms.Label lblBank;
        private System.Windows.Forms.ComboBox cmbBank;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.ComboBox cmbTime;
        private System.Windows.Forms.Button btnBook;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.DataGridView dgvAppts;
    }
}