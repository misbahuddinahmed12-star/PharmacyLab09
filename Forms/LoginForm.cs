using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using Pharmacy.Data;
using Pharmacy.Models;
using Pharmacy.Utils;

namespace Pharmacy.Forms
{
    /// <summary>
    /// Login form. The dashboard is chosen by polymorphism:
    /// user.CreateDashboard() returns AdminForm, OwnerForm or
    /// CustomerForm depending on the real type of the object.
    /// </summary>
    public class LoginForm : Form
    {
        private readonly UserRepository userRepository = new UserRepository();
        private readonly TextBox txtUsername;
        private readonly TextBox txtPassword;
        private readonly Button btnLogin;
        private readonly Label lblMessage;
        private int failedAttempts = 0;

        public LoginForm()
        {
            Ui.Setup(this, "Pharmacy Management System — Login", 480, 580, Ui.Navy);

            Ui.AddLabel(this, "Username", 60, 84, 360, bold: true);
            txtUsername = Ui.AddTextBox(this, 60, 108, 360);

            Ui.AddLabel(this, "Password", 60, 152, 360, bold: true);
            txtPassword = Ui.AddTextBox(this, 60, 176, 360);
            txtPassword.UseSystemPasswordChar = true;   // shows dots
            txtPassword.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    btnLogin.PerformClick();
                    e.SuppressKeyPress = true;
                }
            };

            lblMessage = Ui.AddLabel(this, "", 60, 218, 360);
            lblMessage.ForeColor = Ui.Danger;

            btnLogin = Ui.AddButton(this, "Login", 60, 262, 360);
            btnLogin.Click += btnLogin_Click;

            Button btnRegister = Ui.AddButton(this, "Create New Account", 60, 314, 360, primary: false);
            btnRegister.Click += (s, e) =>
            {
                using (RegisterForm register = new RegisterForm())
                {
                    if (register.ShowDialog(this) == DialogResult.OK)
                    {
                        txtUsername.Text = register.RegisteredUsername;
                        txtPassword.Clear();
                        txtPassword.Focus();
                    }
                }
            };

            Button btnDemo = Ui.AddButton(this, "SQL Injection Demo", 60, 366, 360, primary: false);
            btnDemo.Click += (s, e) =>
            {
                using (InjectionDemoForm demo = new InjectionDemoForm())
                    demo.ShowDialog(this);
            };

            Ui.AddNote(this,
                "Demo accounts (password: 1234)\n" +
                "Admin: admin   Owner: owner   Customer: customer\n" +
                "Pending owner: newowner   Suspended customer: banned",
                60, 428, 360, 76);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";

            // 1) Validate the input BEFORE touching the database.
            if (Validator.IsEmpty(txtUsername.Text) || Validator.IsEmpty(txtPassword.Text))
            {
                lblMessage.Text = "Please enter both username and password.";
                return;
            }

            try
            {
                // 2) Ask the database (parameterized query inside UserRepository).
                string error;
                User user = userRepository.Login(
                    txtUsername.Text.Trim(), txtPassword.Text, out error);

                if (user == null)
                {
                    failedAttempts++;
                    lblMessage.Text = error + " (attempt " + failedAttempts + " of 3)";
                    txtPassword.Clear();
                    txtPassword.Focus();
                    if (failedAttempts >= 3)
                    {
                        btnLogin.Enabled = false;
                        lblMessage.Text = "Too many failed attempts. " +
                                          "Please restart the application.";
                    }
                    return;
                }

                // 3) Success: remember the user and open HIS dashboard.
                failedAttempts = 0;
                Session.CurrentUser = user;
                Form dashboard = user.CreateDashboard();   // polymorphism decides
                dashboard.FormClosed += Dashboard_FormClosed;
                dashboard.Show();
                Hide();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Cannot reach the database.\n\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Runs when the dashboard is closed (Logout button or the X button).
        private void Dashboard_FormClosed(object sender, FormClosedEventArgs e)
        {
            Session.Logout();
            txtUsername.Clear();
            txtPassword.Clear();
            lblMessage.Text = "";
            Show();
            txtUsername.Focus();
        }
    }
}
