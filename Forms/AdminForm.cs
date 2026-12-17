using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using Pharmacy.Data;
using Pharmacy.Models;

namespace Pharmacy.Forms
{
    /// <summary>
    /// Admin dashboard: list every user, search, filter by role/status,
    /// and approve or suspend accounts (with confirmation).
    /// Pending rows are highlighted yellow, Suspended rows light red.
    /// </summary>
    public class AdminForm : Form
    {
        private readonly Admin admin;
        private readonly UserRepository userRepository = new UserRepository();
        private readonly TextBox txtSearch;
        private readonly ComboBox cmbRoleFilter;
        private readonly ComboBox cmbStatusFilter;
        private readonly DataGridView dgvUsers;
        private readonly Label lblCount;

        public AdminForm(Admin admin)
        {
            this.admin = admin;
            Ui.Setup(this, "Admin Dashboard", 980, 680, Ui.Admin);

            Ui.AddLabel(this, "Welcome, " + admin.FullName + " (Admin)", 40, 66, 700, bold: true);

            Ui.AddLabel(this, "Search", 40, 102, 300, bold: true);
            txtSearch = Ui.AddTextBox(this, 40, 126, 340);
            txtSearch.TextChanged += (s, e) => LoadUsers();

            Ui.AddLabel(this, "Role", 400, 102, 200, bold: true);
            cmbRoleFilter = Ui.AddCombo(this, 400, 126, 200);
            cmbRoleFilter.Items.AddRange(new object[]
                { "All Roles", "Admin", "Owner", "Customer" });
            cmbRoleFilter.SelectedIndex = 0;
            cmbRoleFilter.SelectedIndexChanged += (s, e) => LoadUsers();

            Ui.AddLabel(this, "Status", 620, 102, 200, bold: true);
            cmbStatusFilter = Ui.AddCombo(this, 620, 126, 200);
            cmbStatusFilter.Items.AddRange(new object[]
                { "All Status", "Active", "Pending", "Suspended" });
            cmbStatusFilter.SelectedIndex = 0;
            cmbStatusFilter.SelectedIndexChanged += (s, e) => LoadUsers();

            dgvUsers = new DataGridView
            {
                Location = new Point(40, 172),
                Size = new Size(900, 340),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                BackgroundColor = Color.White
            };
            Controls.Add(dgvUsers);

            Button btnApprove = Ui.AddButton(this, "Approve / Activate", 40, 532, 220);
            btnApprove.Click += (s, e) => ChangeStatus("Active");

            Button btnSuspend = Ui.AddButton(this, "Suspend", 280, 532, 220, primary: false);
            btnSuspend.Click += (s, e) => ChangeStatus("Suspended");

            Button btnRefresh = Ui.AddButton(this, "Refresh", 520, 532, 220, primary: false);
            btnRefresh.Click += (s, e) => LoadUsers();

            Button btnLogout = Ui.AddButton(this, "Logout", 760, 532, 180, primary: false);
            btnLogout.Click += (s, e) => Close();   // back to the login form

            lblCount = Ui.AddLabel(this, "", 40, 588, 900);
            Ui.AddNote(this,
                "Yellow rows are Pending (waiting for approval). " +
                "Light red rows are Suspended. The Admin account cannot be changed.",
                40, 616, 900, 44);

            LoadUsers();
        }

        private void LoadUsers()
        {
            try
            {
                DataTable table = userRepository.GetAllUsers(
                    txtSearch.Text.Trim(), cmbRoleFilter.Text, cmbStatusFilter.Text);
                dgvUsers.DataSource = table;
                if (dgvUsers.Columns.Contains("UserId"))
                    dgvUsers.Columns["UserId"].Visible = false;
                lblCount.Text = table.Rows.Count + " user(s) found.";
                HighlightRows();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HighlightRows()
        {
            foreach (DataGridViewRow row in dgvUsers.Rows)
            {
                string status = Convert.ToString(row.Cells["Status"].Value);
                if (status == "Pending")
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 243, 180);
                else if (status == "Suspended")
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 214, 214);
            }
        }

        private int SelectedUserId()
        {
            if (dgvUsers.CurrentRow == null) return -1;
            object value = dgvUsers.CurrentRow.Cells["UserId"].Value;
            return value == null || value == DBNull.Value ? -1 : Convert.ToInt32(value);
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
                "Set " + name + " to '" + newStatus + "'?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes)
                return;

            try
            {
                if (userRepository.ChangeStatus(id, newStatus))
                    LoadUsers();
                else
                    MessageBox.Show("The Admin account cannot be changed.",
                        "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
