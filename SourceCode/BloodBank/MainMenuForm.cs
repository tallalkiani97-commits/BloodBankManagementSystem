using BloodBank;
using System;
using System.Windows.Forms;

namespace BloodBankGUI
{
    public partial class MainMenuForm : Form
    {
        public MainMenuForm()
        {
            InitializeComponent();
        }

        private void btnDonor_Click(object sender, EventArgs e)
        {
            new DonorForm().ShowDialog();
        }

        private void btnAppointment_Click(object sender, EventArgs e)
        {
            new AppointmentForm().ShowDialog();
        }

        private void btnBloodRequest_Click(object sender, EventArgs e)
        {
            new BloodRequestForm().ShowDialog();
        }

        private void btnSearchBlood_Click(object sender, EventArgs e)
        {
            new SearchBloodForm().ShowDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to exit?", "Exit",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}