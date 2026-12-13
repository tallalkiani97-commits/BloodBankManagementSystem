using BloodBank;
using Microsoft.VisualBasic;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BloodBank
{
    public partial class AppointmentForm : Form
    {
        private int selectedApptId = 0;

        public AppointmentForm()
        {
            InitializeComponent();
        }

        // =====================================================================
        // FORM LOAD
        // =====================================================================
        private void AppointmentForm_Load(object sender, EventArgs e)
        {
            LoadDropdowns();
            LoadAppointments();
            dtpDate.MinDate = DateTime.Today; // Past date disable
        }

        // =====================================================================
        // DATABASE QUERY 1 — Dropdowns (Donor & Blood Bank)
        // =====================================================================
        private void LoadDropdowns()
        {
            try
            {
                // Query: Donors load karna
                string qDonor = "SELECT donor_id, full_name FROM donor ORDER BY full_name";
                DataTable dtDonor = DBHelper.GetData(qDonor);
                cmbDonor.DataSource = dtDonor;
                cmbDonor.DisplayMember = "full_name";
                cmbDonor.ValueMember = "donor_id";
                cmbDonor.SelectedIndex = -1;

                // Query: Blood Banks load karna
                string qBank = "SELECT bank_id, bank_name FROM blood_bank ORDER BY bank_name";
                DataTable dtBank = DBHelper.GetData(qBank);
                cmbBank.DataSource = dtBank;
                cmbBank.DisplayMember = "bank_name";
                cmbBank.ValueMember = "bank_id";
                cmbBank.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading dropdowns: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        // DATABASE QUERY 2 — Load Appointments Grid
        // =====================================================================
        private void LoadAppointments()
        {
            try
            {
                string query = @"SELECT a.appointment_id, 
                                        d.full_name AS [Donor Name], 
                                        b.bank_name AS [Blood Bank],
                                        a.appointment_date AS [Date], 
                                        a.time_slot AS [Time], 
                                        a.status AS [Status]
                                 FROM appointment a
                                 JOIN donor d ON a.donor_id = d.donor_id
                                 JOIN blood_bank b ON a.bank_id = b.bank_id
                                 ORDER BY a.appointment_id DESC";

                dgvAppts.DataSource = DBHelper.GetData(query);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading appointments: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        // INSERT — via STORED PROCEDURE: book_appointment
        // =====================================================================
        private void btnBook_Click(object sender, EventArgs e)
        {
            // --- Validation ---
            if (cmbDonor.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a donor.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cmbBank.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a blood bank.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cmbTime.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a time slot.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (dtpDate.Value.Date < DateTime.Today)
            {
                MessageBox.Show("Appointment date cannot be in the past.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // --- Insert via Stored Procedure ---
            try
            {
                DBHelper.ExecuteProcedure("book_appointment",
                    new SqlParameter("@donor", (int)cmbDonor.SelectedValue),
                    new SqlParameter("@bank", (int)cmbBank.SelectedValue),
                    new SqlParameter("@date", dtpDate.Value.Date),
                    new SqlParameter("@time", cmbTime.SelectedItem.ToString())
                );

                MessageBox.Show("Appointment booked successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadAppointments();
            }
            catch (SqlException ex)
            {
                // Yahan SP ke THROW errors show honge (e.g., "Already booked", "Donor not eligible")
                MessageBox.Show("Database error:\n" + ex.Message, "Booking Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        // UPDATE — via STORED PROCEDURE: cancel_appt
        // =====================================================================
        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (selectedApptId == 0)
            {
                MessageBox.Show("Please click on an appointment row in the grid first.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Are you sure you want to cancel this appointment?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                DBHelper.ExecuteProcedure("cancel_appt",
                    new SqlParameter("@appt_id", selectedApptId)
                );

                MessageBox.Show("Appointment cancelled successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadAppointments();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Cancellation failed:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        // SEARCH — by Donor Name
        // =====================================================================
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string s = txtSearch.Text.Trim();
            if (string.IsNullOrWhiteSpace(s)) { LoadAppointments(); return; }

            try
            {
                string query = @"SELECT a.appointment_id, 
                                        d.full_name AS [Donor Name], 
                                        b.bank_name AS [Blood Bank],
                                        a.appointment_date AS [Date], 
                                        a.time_slot AS [Time], 
                                        a.status AS [Status]
                                 FROM appointment a
                                 JOIN donor d ON a.donor_id = d.donor_id
                                 JOIN blood_bank b ON a.bank_id = b.bank_id
                                 WHERE d.full_name LIKE '%" + s + "%' ORDER BY a.appointment_id DESC";

                dgvAppts.DataSource = DBHelper.GetData(query);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        // GRID CLICK — Row select karke upar fields fill karna aur MinDate ka masla fix
        // =====================================================================
        private void dgvAppts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvAppts.Rows[e.RowIndex];

            // ID save karein
            selectedApptId = Convert.ToInt32(row.Cells["appointment_id"].Value);

            // Upar fields mein data fill karein
            string donorName = row.Cells["Donor Name"].Value?.ToString();
            cmbDonor.Text = donorName;

            string bankName = row.Cells["Blood Bank"].Value?.ToString();
            cmbBank.Text = bankName;

            // --- DATE FIX (MinDate handle karna) ---
            if (row.Cells["Date"].Value != null && row.Cells["Date"].Value != DBNull.Value)
            {
                DateTime selectedDate = Convert.ToDateTime(row.Cells["Date"].Value).Date;

                // MinDate temporarily hatao
                dtpDate.MinDate = DateTimePicker.MinimumDateTime;

                // Date set karo
                dtpDate.Value = selectedDate;

                // Wapas se MinDate lagao (Restriction barqarar rakhne ke liye)
                dtpDate.MinDate = DateTime.Today;
            }
            // ---------------------------------------

            string time = row.Cells["Time"].Value?.ToString();
            cmbTime.SelectedItem = time;

            // Status check karein
            string status = row.Cells["Status"].Value?.ToString();
            if (status == "Completed" || status == "Cancelled" || status == "No-Show")
            {
                btnCancel.Enabled = false;
                MessageBox.Show("This appointment is already " + status + " and cannot be cancelled.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                btnCancel.Enabled = true;
            }
        }

        // =====================================================================
        // HELPERS
        // =====================================================================
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadAppointments();
            txtSearch.Clear();
            ClearFields();
        }

        private void ClearFields()
        {
            selectedApptId = 0;
            cmbDonor.SelectedIndex = -1;
            cmbBank.SelectedIndex = -1;
            cmbTime.SelectedIndex = -1;
            dtpDate.Value = DateTime.Today;
            btnCancel.Enabled = true;
        }
    }
}