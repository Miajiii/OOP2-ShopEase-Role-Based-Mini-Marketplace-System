using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using ShopEase.Data;
using ShopEase.Models;

namespace ShopEase.Forms
{
    public partial class SuperAdminForm : Form
    {
        private readonly SuperAdmin currentAdmin;
        private readonly UserRepository userRepository = new UserRepository();

        public SuperAdminForm(SuperAdmin admin)
        {
            InitializeComponent();
            currentAdmin = admin;
            lblWelcome.Text = "Welcome, " + currentAdmin.FullName;

            cmbRoleFilter.SelectedIndex = 0;   
            cmbStatusFilter.SelectedIndex = 0; 
            LoadUsers();
        }

        private void LoadUsers()
        {
            DataTable dt = userRepository.GetUsers(
                txtSearch.Text,
                cmbRoleFilter.Text,
                cmbStatusFilter.Text);

            dgvUsers.DataSource = dt;

            int pendingCount = 0;
            foreach (DataRow row in dt.Rows)
            {
                if (row["Status"].ToString() == "Pending")
                    pendingCount++;
            }

            lblStats.Text = string.Format("Users: {0}   Pending approvals: {1}   Platform sales: Tk 0.00",
                dt.Rows.Count, pendingCount);
        }

        private void dgvUsers_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow row in dgvUsers.Rows)
            {
                object statusObj = row.Cells["Status"].Value;
                if (statusObj == null) continue;

                string status = statusObj.ToString();
                if (status == "Pending")
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 249, 196); 
                }
                else if (status == "Suspended")
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 224, 224); 
                }
            }
        }

        private void FilterChanged(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private int SelectedUserId()
        {
            if (dgvUsers.CurrentRow == null) return -1;
            return Convert.ToInt32(dgvUsers.CurrentRow.Cells["ID"].Value);
        }

        private void ChangeStatus(string newStatus)
        {
            int id = SelectedUserId();
            if (id < 0)
            {
                MessageBox.Show("Select a user first.", "No selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string name = dgvUsers.CurrentRow.Cells["FullName"].Value.ToString();
            DialogResult answer = MessageBox.Show(
                "Set " + name + " to '" + newStatus + "'?",
                "Confirm",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
                return;

            if (userRepository.ChangeStatus(id, newStatus))
            {
                LoadUsers();
            }
            else
            {
                MessageBox.Show("The Super Admin account cannot be changed.", "Not allowed",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnApprove_Click(object sender, EventArgs e)
        {
            ChangeStatus("Active");
        }

        private void btnSuspend_Click(object sender, EventArgs e)
        {
            ChangeStatus("Suspended");
        }

        private void btnCategories_Click(object sender, EventArgs e)
        {
            using (CategoriesForm form = new CategoriesForm())
            {
                form.ShowDialog(this);
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
