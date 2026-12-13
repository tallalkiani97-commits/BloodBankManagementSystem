using BloodBank;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BloodBank
{
    public partial class BloodRequestForm : Form
    {
        public BloodRequestForm()
        {
            InitializeComponent();
        }

        // =====================================================================
        // FORM LOAD
        // =====================================================================
        private void BloodRequestForm_Load(object sender, EventArgs e)
        {
            LoadDropdowns();
            LoadRequests();
        }

        // =====================================================================
        // DATABASE QUERY 1 — Load Patients & Blood Banks
        // =====================================================================
        private void LoadDropdowns()
        {
            try
            {
                string qPat = "SELECT patient_id, full_name, hospital_id FROM patient ORDER BY full_name";
                DataTable dtPat = DBHelper.GetData(qPat);
                cmbPatient.DataSource = dtPat;
                cmbPatient.DisplayMember = "full_name";
                cmbPatient.ValueMember = "patient_id";
                cmbPatient.SelectedIndex = -1;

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

        // Auto-fill Hospital Name when Patient is selected
        private void cmbPatient_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPatient.SelectedIndex == -1)
            {
                txtHospital.Text = "";
                return;
            }

            try
            {
                DataRowView row = (DataRowView)cmbPatient.SelectedItem;
                int hospitalId = Convert.ToInt32(row["hospital_id"]);

                string query = "SELECT hospital_name FROM hospital WHERE hospital_id = " + hospitalId;
                DataTable dtHosp = DBHelper.GetData(query);

                if (dtHosp.Rows.Count > 0)
                    txtHospital.Text = dtHosp.Rows[0]["hospital_name"].ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error fetching hospital: " + ex.Message, "Error");
            }
        }

        // =====================================================================
        // DATABASE QUERY 2 — Load Requests Grid
        // =====================================================================
        private void LoadRequests()
        {
            try
            {
                string query = @"SELECT r.request_id, 
                                        p.full_name AS [Patient Name], 
                                        h.hospital_name AS [Hospital],
                                        b.bank_name AS [Blood Bank],
                                        r.blood_group AS [Blood Group], 
                                        r.units_required AS [Units], 
                                        r.request_date AS [Date],
                                        r.urgency AS [Urgency], 
                                        r.status AS [Status]
                                 FROM blood_request r
                                 JOIN patient p ON r.patient_id = p.patient_id
                                 JOIN hospital h ON r.hospital_id = h.hospital_id
                                 JOIN blood_bank b ON r.bank_id = b.bank_id
                                 ORDER BY r.request_id DESC";

                dgvRequests.DataSource = DBHelper.GetData(query);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading requests: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        // GRID CLICK — Click karne par upar fields fill hona
        // =====================================================================
        private void dgvRequests_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvRequests.Rows[e.RowIndex];

            // 1. Patient ka naam select karna
            string patientName = row.Cells["Patient Name"].Value?.ToString();
            cmbPatient.Text = patientName;

            // 2. Blood Bank select karna
            string bankName = row.Cells["Blood Bank"].Value?.ToString();
            cmbBank.Text = bankName;

            // 3. Blood Group select karna
            string bg = row.Cells["Blood Group"].Value?.ToString();
            cmbBloodGroup.SelectedItem = bg;

            // 4. Units fill karna
            txtUnits.Text = row.Cells["Units"].Value?.ToString();

            // 5. Urgency select karna
            string urgency = row.Cells["Urgency"].Value?.ToString();
            cmbUrgency.SelectedItem = urgency;

            // 6. Hospital fill karna
            txtHospital.Text = row.Cells["Hospital"].Value?.ToString();
        }

        // =====================================================================
        // INSERT — Duplicate Check ke sath
        // =====================================================================
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (cmbPatient.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a patient.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }
            if (cmbBank.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a blood bank.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }
            if (cmbBloodGroup.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a blood group.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }
            if (cmbUrgency.SelectedIndex == -1)
            {
                MessageBox.Show("Please select urgency level.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }

            int units;
            if (!int.TryParse(txtUnits.Text, out units) || units <= 0)
            {
                MessageBox.Show("Units required must be a positive number.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }

            DataRowView row = (DataRowView)cmbPatient.SelectedItem;
            int hospitalId = Convert.ToInt32(row["hospital_id"]);
            int patientId = (int)cmbPatient.SelectedValue;
            int bankId = (int)cmbBank.SelectedValue;
            string bloodGroup = cmbBloodGroup.SelectedItem.ToString();

            // --- DUPLICATE CHECK ---
            try
            {
                string checkQuery = $@"SELECT COUNT(*) FROM blood_request 
                                       WHERE patient_id = {patientId} 
                                       AND bank_id = {bankId} 
                                       AND blood_group = '{bloodGroup}' 
                                       AND status = 'Pending'";

                DataTable dtCheck = DBHelper.GetData(checkQuery);
                int existingCount = Convert.ToInt32(dtCheck.Rows[0][0]);

                if (existingCount > 0)
                {
                    DialogResult result = MessageBox.Show(
                        "Are you sure to re-enter?\nA similar pending request for this patient and blood group already exists in this blood bank.",
                        "Duplicate Request Found",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (result == DialogResult.No)
                    {
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error checking duplicate request: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // --- Insert ---
            try
            {
                DBHelper.ExecuteProcedure("make_blood_request",
                    new SqlParameter("@pat_id", patientId),
                    new SqlParameter("@hosp", hospitalId),
                    new SqlParameter("@bank", bankId),
                    new SqlParameter("@bg", bloodGroup),
                    new SqlParameter("@qty", units),
                    new SqlParameter("@urgency", cmbUrgency.SelectedItem.ToString())
                );

                MessageBox.Show("Blood request submitted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadRequests();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error:\n" + ex.Message, "Submit Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        // FULFILL REQUEST
        // =====================================================================
        private void btnIssue_Click(object sender, EventArgs e)
        {
            if (dgvRequests.CurrentRow == null)
            {
                MessageBox.Show("Please select a request from the grid first.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int requestId = Convert.ToInt32(dgvRequests.CurrentRow.Cells["request_id"].Value);
            string status = dgvRequests.CurrentRow.Cells["Status"].Value.ToString();
            string requiredBG = dgvRequests.CurrentRow.Cells["Blood Group"].Value.ToString();
            int unitsRequired = Convert.ToInt32(dgvRequests.CurrentRow.Cells["Units"].Value ?? 0);

            if (status != "Pending" && status != "Approved")
            {
                MessageBox.Show("This request is already " + status + ". Cannot issue blood.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string qCount = "SELECT COUNT(*) FROM blood_unit WHERE status = 'Available' AND blood_group = '" + requiredBG + "'";
                DataTable dtCount = DBHelper.GetData(qCount);
                int availableCount = Convert.ToInt32(dtCount.Rows[0][0]);

                if (availableCount < unitsRequired)
                {
                    MessageBox.Show($"Insufficient stock! This request requires {unitsRequired} unit(s) of {requiredBG}, but only {availableCount} unit(s) are available in the inventory.",
                                    "Out of Stock", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string qUnits = $"SELECT TOP {unitsRequired} unit_id FROM blood_unit WHERE status = 'Available' AND blood_group = '{requiredBG}'";
                DataTable dtUnits = DBHelper.GetData(qUnits);

                int staffId = 1;

                foreach (DataRow row in dtUnits.Rows)
                {
                    int unitId = Convert.ToInt32(row["unit_id"]);

                    DBHelper.ExecuteProcedure("issue_blood",
                        new SqlParameter("@req_id", requestId),
                        new SqlParameter("@unit", unitId),
                        new SqlParameter("@staff", staffId),
                        new SqlParameter("@remarks", "Fulfilled via GUI")
                    );
                }

                MessageBox.Show($"Success! {unitsRequired} unit(s) of {requiredBG} have been issued.\nRequest status updated to Fulfilled.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadRequests();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error:\n" + ex.Message, "Issue Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        // SEARCH
        // =====================================================================
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string s = txtSearch.Text.Trim();
            if (string.IsNullOrWhiteSpace(s)) { LoadRequests(); return; }

            try
            {
                string query = @"SELECT r.request_id, 
                                        p.full_name AS [Patient Name], 
                                        h.hospital_name AS [Hospital],
                                        b.bank_name AS [Blood Bank],
                                        r.blood_group AS [Blood Group], 
                                        r.units_required AS [Units], 
                                        r.request_date AS [Date],
                                        r.urgency AS [Urgency], 
                                        r.status AS [Status]
                                 FROM blood_request r
                                 JOIN patient p ON r.patient_id = p.patient_id
                                 JOIN hospital h ON r.hospital_id = h.hospital_id
                                 JOIN blood_bank b ON r.bank_id = b.bank_id
                                 WHERE p.full_name LIKE '%" + s + @"%'
                                    OR r.status LIKE '%" + s + @"%'
                                 ORDER BY r.request_id DESC";

                dgvRequests.DataSource = DBHelper.GetData(query);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        // HELPERS
        // =====================================================================
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadRequests();
            txtSearch.Clear();
            ClearFields();
        }

        private void btnClear_Click(object sender, EventArgs e) { ClearFields(); }

        private void ClearFields()
        {
            cmbPatient.SelectedIndex = -1;
            cmbBank.SelectedIndex = -1;
            cmbBloodGroup.SelectedIndex = -1;
            cmbUrgency.SelectedIndex = -1;
            txtUnits.Clear();
            txtHospital.Clear();
        }
    }
}