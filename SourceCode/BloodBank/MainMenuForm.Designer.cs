namespace BloodBankGUI
{
    partial class MainMenuForm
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
            lblTitle = new Label();
            btnDonor = new Button();
            btnAppointment = new Button();
            btnBloodRequest = new Button();
            btnSearchBlood = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.DarkRed;
            lblTitle.Location = new Point(100, 40);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(600, 50);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Blood Bank & Donor Management System";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnDonor
            // 
            btnDonor.BackColor = Color.SteelBlue;
            btnDonor.FlatStyle = FlatStyle.Flat;
            btnDonor.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnDonor.ForeColor = Color.White;
            btnDonor.Location = new Point(250, 150);
            btnDonor.Name = "btnDonor";
            btnDonor.Size = new Size(300, 55);
            btnDonor.TabIndex = 2;
            btnDonor.Text = "Donor Management";
            btnDonor.UseVisualStyleBackColor = false;
            btnDonor.Click += btnDonor_Click;
            // 
            // btnAppointment
            // 
            btnAppointment.BackColor = Color.MediumSeaGreen;
            btnAppointment.FlatStyle = FlatStyle.Flat;
            btnAppointment.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnAppointment.ForeColor = Color.White;
            btnAppointment.Location = new Point(250, 220);
            btnAppointment.Name = "btnAppointment";
            btnAppointment.Size = new Size(300, 55);
            btnAppointment.TabIndex = 3;
            btnAppointment.Text = "Appointment Management";
            btnAppointment.UseVisualStyleBackColor = false;
            btnAppointment.Click += btnAppointment_Click;
            // 
            // btnBloodRequest
            // 
            btnBloodRequest.BackColor = Color.Crimson;
            btnBloodRequest.FlatStyle = FlatStyle.Flat;
            btnBloodRequest.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnBloodRequest.ForeColor = Color.White;
            btnBloodRequest.Location = new Point(250, 290);
            btnBloodRequest.Name = "btnBloodRequest";
            btnBloodRequest.Size = new Size(300, 55);
            btnBloodRequest.TabIndex = 4;
            btnBloodRequest.Text = "Blood Request";
            btnBloodRequest.UseVisualStyleBackColor = false;
            btnBloodRequest.Click += btnBloodRequest_Click;
            // 
            // btnSearchBlood
            // 
            btnSearchBlood.BackColor = Color.DarkOrange;
            btnSearchBlood.FlatStyle = FlatStyle.Flat;
            btnSearchBlood.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnSearchBlood.ForeColor = Color.White;
            btnSearchBlood.Location = new Point(250, 360);
            btnSearchBlood.Name = "btnSearchBlood";
            btnSearchBlood.Size = new Size(300, 55);
            btnSearchBlood.TabIndex = 5;
            btnSearchBlood.Text = "Search Available Blood";
            btnSearchBlood.UseVisualStyleBackColor = false;
            btnSearchBlood.Click += btnSearchBlood_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.DimGray;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnExit.ForeColor = Color.White;
            btnExit.Location = new Point(250, 430);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(300, 55);
            btnExit.TabIndex = 6;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // MainMenuForm
            // 
            BackColor = Color.White;
            ClientSize = new Size(800, 520);
            Controls.Add(lblTitle);
            Controls.Add(btnDonor);
            Controls.Add(btnAppointment);
            Controls.Add(btnBloodRequest);
            Controls.Add(btnSearchBlood);
            Controls.Add(btnExit);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainMenuForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Blood Bank Management System";
            ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnDonor;
        private System.Windows.Forms.Button btnAppointment;
        private System.Windows.Forms.Button btnBloodRequest;
        private System.Windows.Forms.Button btnSearchBlood;
        private System.Windows.Forms.Button btnExit;
    }
}