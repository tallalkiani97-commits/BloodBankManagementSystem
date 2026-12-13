using BloodBank;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BloodBank
{
    public partial class SearchBloodForm : Form
    {
        public SearchBloodForm()
        {
            InitializeComponent();
        }

        // =====================================================================
        // FORM LOAD — Load Cities & Overall Inventory
        // =====================================================================
        private void SearchBloodForm_Load(object sender, EventArgs e)
        {
            LoadCities();
            LoadOverallInventory(); // Form khulte hi sara data dikhado
        }

        // =====================================================================
        // DATABASE QUERY 1 — Load Cities into ComboBox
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
                MessageBox.Show("Error loading cities: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        // DATABASE QUERY 2 — Load ALL Available Blood (Top Grid)
        // =====================================================================
        // =====================================================================
        // DATABASE QUERY 2 — Load ALL Blood (All Statuses)
        // =====================================================================
        private void LoadOverallInventory()
        {
            try
            {
                // Har bank ke pas kis group ka kitna stock hai, har status ke hisaab se count karke la rahe hain
                string query = @"SELECT b.bank_name AS [Blood Bank], c.city_name AS [City], 
                                u.blood_group AS [Blood Group], 
                                SUM(CASE WHEN u.status = 'Available' THEN 1 ELSE 0 END) AS [Available],
                                SUM(CASE WHEN u.status = 'Reserved' THEN 1 ELSE 0 END) AS [Reserved],
                                SUM(CASE WHEN u.status = 'Issued' THEN 1 ELSE 0 END) AS [Issued],
                                SUM(CASE WHEN u.status = 'Expired' THEN 1 ELSE 0 END) AS [Expired],
                                SUM(CASE WHEN u.status = 'Discarded' THEN 1 ELSE 0 END) AS [Discarded],
                                COUNT(u.unit_id) AS [Total Units]
                         FROM blood_unit u
                         JOIN blood_bank b ON u.bank_id = b.bank_id
                         JOIN city c ON b.city_id = c.city_id
                         GROUP BY b.bank_name, c.city_name, u.blood_group
                         ORDER BY b.bank_name, u.blood_group";

                DataTable dt = DBHelper.GetData(query);
                dgvAllInventory.DataSource = dt;

                // Agar data khali hai toh user ko batao
                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Currently, there are no blood units in any bank.", "Inventory Empty", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading inventory: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        // SEARCH BUTTON LOGIC — SP + Function dono call honge
        // =====================================================================
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (cmbCity.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a city.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }
            if (cmbBloodGroup.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a blood group.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }

            int cityId = (int)cmbCity.SelectedValue;
            string bg = cmbBloodGroup.SelectedItem.ToString();

            try
            {
                // 1. STORED PROCEDURE CALL (Summary)
                using (SqlConnection con = new SqlConnection(DBHelper.connectionString))
                using (SqlCommand cmd = new SqlCommand("search_blood", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@city", cityId);
                    cmd.Parameters.AddWithValue("@bg", bg);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dtSummary = new DataTable();
                    da.Fill(dtSummary);

                    dgvSummary.DataSource = dtSummary;
                }

                // 2. INLINE TABLE-VALUED FUNCTION CALL (Details)
                using (SqlConnection con = new SqlConnection(DBHelper.connectionString))
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.find_blood_in_city(@p_city, @p_bg)", con))
                {
                    cmd.Parameters.AddWithValue("@p_city", cityId);
                    cmd.Parameters.AddWithValue("@p_bg", bg);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dtDetails = new DataTable();
                    da.Fill(dtDetails);

                    dgvDetails.DataSource = dtDetails;
                }

                if (dgvSummary.Rows.Count == 0 && dgvDetails.Rows.Count == 0)
                {
                    MessageBox.Show("No available blood units found for this city and blood group.", "Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search failed:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        // CLEAR BUTTON LOGIC
        // =====================================================================
        private void btnClear_Click(object sender, EventArgs e)
        {
            cmbCity.SelectedIndex = -1;
            cmbBloodGroup.SelectedIndex = -1;
            dgvSummary.DataSource = null;
            dgvDetails.DataSource = null;
        }
    }
}