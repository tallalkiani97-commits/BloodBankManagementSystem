using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Xml.Linq;

namespace BloodBank
{
    public partial class DonorForm : Form
    {
        private int selectedDonorId = 0;

        public DonorForm()
        {
            InitializeComponent();
        }

        // =====================================================================
        // FORM LOAD
        // =====================================================================
        private void DonorForm_Load(object sender, EventArgs e)
        {
            LoadCities();
            LoadDonors();
        }

        // =====================================================================
        // DATABASE QUERY 1 — Load cities (for dropdown)
        // =====================================================================
        private void LoadCities()
        {
            try
            {
                string query = "SELECT city_id, city_name FROM city ORDER BY city_name";
                DataTable dt = DBHelper.GetData(query);

                cmbCity.DataSource = dt;
                cmbCity.DisplayMember = "city_name";
                cmbCity.ValueMember = "city_id";
                cmbCity.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading cities: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        // DATABASE QUERY 2 — Load all donors (for grid view)
        // =====================================================================
        private void LoadDonors()
        {
            try
            {
                string query = @"SELECT d.donor_id, 
                                        d.full_name   AS [Name], 
                                        d.gender      AS [Gender],
                                        d.blood_group AS [Blood Group],
                                        d.cnic        AS [CNIC],
                                        d.phone       AS [Phone],
                                        d.email       AS [Email],
                                        c.city_name   AS [City],
                                        d.weight_kg   AS [Weight],
                                        d.is_eligible AS [Eligible]
                                 FROM donor d
                                 JOIN city c ON d.city_id = c.city_id
                                 ORDER BY d.donor_id DESC";

                dgvDonors.DataSource = DBHelper.GetData(query);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading donors: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        // INSERT — via STORED PROCEDURE: add_new_donor
        // =====================================================================
        private void btnAdd_Click(object sender, EventArgs e)
        {
            // --- Validation ---
            if (string.IsNullOrWhiteSpace(txtName.Text) || txtName.Text.Trim().Length < 3)
            {
                MessageBox.Show("Full name must be at least 3 characters.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus(); return;
            }
            if (cmbGender.SelectedIndex == -1)
            {
                MessageBox.Show("Please select gender.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }
            if (cmbBloodGroup.SelectedIndex == -1)
            {
                MessageBox.Show("Please select blood group.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }
            if (!Regex.IsMatch(txtCNIC.Text.Trim(), @"^\d{5}-\d{7}-\d$"))
            {
                MessageBox.Show("CNIC format must be: XXXXX-XXXXXXX-X", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCNIC.Focus(); return;
            }
            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Phone is required.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }
            if (cmbCity.SelectedIndex == -1)
            {
                MessageBox.Show("Please select city.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }
            decimal weight;
            if (!decimal.TryParse(txtWeight.Text, out weight) || weight < 50)
            {
                MessageBox.Show("Weight must be a number >= 50 kg.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }

            // --- Insert via Stored Procedure ---
            try
            {
                DBHelper.ExecuteProcedure("add_new_donor",
                    new SqlParameter("@name", txtName.Text.Trim()),
                    new SqlParameter("@gender", cmbGender.SelectedItem.ToString()),
                    new SqlParameter("@dob", dtpDOB.Value.Date),
                    new SqlParameter("@bg", cmbBloodGroup.SelectedItem.ToString()),
                    new SqlParameter("@cnic", txtCNIC.Text.Trim()),
                    new SqlParameter("@phone", txtPhone.Text.Trim()),
                    new SqlParameter("@email", string.IsNullOrWhiteSpace(txtEmail.Text)
                                                    ? (object)DBNull.Value : txtEmail.Text.Trim()),
                    new SqlParameter("@city", (int)cmbCity.SelectedValue),
                    new SqlParameter("@weight", weight)
                );

                MessageBox.Show("Donor added successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadDonors();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error:\n" + ex.Message, "Insert Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        // UPDATE — plain UPDATE query (with parameters)
        // =====================================================================
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedDonorId == 0)
            {
                MessageBox.Show("Please select a donor row first.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information); return;
            }

            decimal weight;
            if (!decimal.TryParse(txtWeight.Text, out weight) || weight < 50)
            {
                MessageBox.Show("Weight must be a number >= 50 kg.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }

            string query = @"UPDATE donor
                             SET full_name       = @name,
                                 gender          = @gender,
                                 date_of_birth   = @dob,
                                 blood_group     = @bg,
                                 phone           = @phone,
                                 email           = @email,
                                 city_id         = @city,
                                 weight_kg       = @weight,
                                 is_eligible     = @elig
                             WHERE donor_id = @id";

            try
            {
                using (SqlConnection con = new SqlConnection(DBHelper.connectionString))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@gender", cmbGender.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@dob", dtpDOB.Value.Date);
                    cmd.Parameters.AddWithValue("@bg", cmbBloodGroup.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@phone", txtPhone.Text.Trim());
                    cmd.Parameters.AddWithValue("@email", string.IsNullOrWhiteSpace(txtEmail.Text)
                                                               ? (object)DBNull.Value : txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@city", (int)cmbCity.SelectedValue);
                    cmd.Parameters.AddWithValue("@weight", weight);
                    cmd.Parameters.AddWithValue("@elig", chkEligible.Checked);
                    cmd.Parameters.AddWithValue("@id", selectedDonorId);

                    con.Open();
                    int rows = cmd.ExecuteNonQuery();
                    MessageBox.Show(rows + " record(s) updated successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDonors();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update failed: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        // DELETE — plain DELETE query
        // =====================================================================
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedDonorId == 0)
            {
                MessageBox.Show("Please select a donor first.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information); return;
            }

            if (MessageBox.Show("Are you sure you want to delete this donor?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                string query = "DELETE FROM donor WHERE donor_id = " + selectedDonorId;
                int rows = DBHelper.ExecuteQuery(query);

                MessageBox.Show(rows + " record deleted.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadDonors();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Cannot delete — donor has related records (donations/appointments).\n\n" + ex.Message,
                    "Delete Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        // SEARCH — filter by name/CNIC/phone
        // =====================================================================
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string s = txtSearch.Text.Trim();
            if (string.IsNullOrWhiteSpace(s)) { LoadDonors(); return; }

            try
            {
                string query = @"SELECT d.donor_id,
                                        d.full_name   AS [Name],
                                        d.gender      AS [Gender],
                                        d.blood_group AS [Blood Group],
                                        d.cnic        AS [CNIC],
                                        d.phone       AS [Phone],
                                        d.email       AS [Email],
                                        c.city_name   AS [City],
                                        d.weight_kg   AS [Weight],
                                        d.is_eligible AS [Eligible]
                                 FROM donor d
                                 JOIN city c ON d.city_id = c.city_id
                                 WHERE d.full_name LIKE '%" + s + @"%'
                                    OR d.cnic      LIKE '%" + s + @"%'
                                    OR d.phone     LIKE '%" + s + @"%'";

                dgvDonors.DataSource = DBHelper.GetData(query);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        // GRID ROW CLICK — populate fields for update/delete
        // =====================================================================
        private void dgvDonors_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow r = dgvDonors.Rows[e.RowIndex];

            selectedDonorId = Convert.ToInt32(r.Cells["donor_id"].Value);
            txtName.Text = r.Cells["Name"].Value?.ToString();
            cmbGender.SelectedItem = r.Cells["Gender"].Value?.ToString();
            cmbBloodGroup.SelectedItem = r.Cells["Blood Group"].Value?.ToString();
            txtCNIC.Text = r.Cells["CNIC"].Value?.ToString();
            txtPhone.Text = r.Cells["Phone"].Value?.ToString();
            txtEmail.Text = r.Cells["Email"].Value?.ToString();
            txtWeight.Text = r.Cells["Weight"].Value?.ToString();
            cmbCity.Text = r.Cells["City"].Value?.ToString();

            if (r.Cells["Eligible"].Value != null)
                chkEligible.Checked = Convert.ToBoolean(r.Cells["Eligible"].Value);
        }

        // =====================================================================
        // CLEAR FIELDS
        // =====================================================================
        private void btnClear_Click(object sender, EventArgs e) { ClearFields(); }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadDonors();
            txtSearch.Clear();
        }

        private void ClearFields()
        {
            selectedDonorId = 0;
            txtName.Clear();
            txtCNIC.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtWeight.Clear();
            cmbGender.SelectedIndex = -1;
            cmbBloodGroup.SelectedIndex = -1;
            cmbCity.SelectedIndex = -1;
            dtpDOB.Value = DateTime.Now.AddYears(-20);
            chkEligible.Checked = true;
            txtSearch.Clear();
        }
    }
}