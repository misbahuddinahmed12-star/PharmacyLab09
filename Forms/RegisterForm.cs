using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using Pharmacy.Data;
using Pharmacy.Utils;

namespace Pharmacy.Forms
{
    /// <summary>
    /// Registration form with ErrorProvider validation and
    /// duplicate username/email checks.
    /// Customers become Active immediately; Owners start as Pending
    /// and cannot log in until the Admin approves them.
    /// </summary>
    public class RegisterForm : Form
    {
        private readonly UserRepository userRepository = new UserRepository();
        private readonly ErrorProvider errorProvider = new ErrorProvider();

        private readonly TextBox txtFullName;
        private readonly TextBox txtUsername;
        private readonly TextBox txtEmail;
        private readonly TextBox txtPassword;
        private readonly TextBox txtConfirmPassword;
        private readonly ComboBox cmbRole;
        private readonly GroupBox grpCustomer;
        private readonly TextBox txtPhone;
        private readonly ComboBox cmbCity;

        public string RegisteredUsername { get; private set; }

        public RegisterForm()
        {
            Ui.Setup(this, "Create New Account", 560, 800, Ui.Customer);

            Ui.AddLabel(this, "Full Name", 60, 72, 440, bold: true);
            txtFullName = Ui.AddTextBox(this, 60, 96, 440);
            txtFullName.MaxLength = 100;

            Ui.AddLabel(this, "Username", 60, 138, 440, bold: true);
            txtUsername = Ui.AddTextBox(this, 60, 162, 440);
            txtUsername.MaxLength = 50;

            Ui.AddLabel(this, "Email", 60, 204, 440, bold: true);
            txtEmail = Ui.AddTextBox(this, 60, 228, 440);
            txtEmail.MaxLength = 100;

            Ui.AddLabel(this, "Password", 60, 270, 440, bold: true);
            txtPassword = Ui.AddTextBox(this, 60, 294, 440);
            txtPassword.UseSystemPasswordChar = true;

            Ui.AddLabel(this, "Confirm Password", 60, 336, 440, bold: true);
            txtConfirmPassword = Ui.AddTextBox(this, 60, 360, 440);
            txtConfirmPassword.UseSystemPasswordChar = true;

            Ui.AddLabel(this, "Register As", 60, 402, 440, bold: true);
            cmbRole = Ui.AddCombo(this, 60, 426, 440);
            cmbRole.Items.AddRange(new object[] { "Customer", "Owner" });
            cmbRole.SelectedIndex = 0;
            cmbRole.SelectedIndexChanged += (s, e) => UpdateCustomerGroup();

            // Customer-only info (phone + city), enabled by the ComboBox.
            grpCustomer = new GroupBox
            {
                Text = "Customer Information",
                Location = new Point(60, 472),
                Size = new Size(440, 140),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            Controls.Add(grpCustomer);

            Label lblPhone = new Label
            {
                Text = "Phone Number",
                Location = new Point(20, 30),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            grpCustomer.Controls.Add(lblPhone);
            txtPhone = new TextBox
            {
                Location = new Point(20, 54),
                Size = new Size(400, 28)
            };
            grpCustomer.Controls.Add(txtPhone);

            Label lblCity = new Label
            {
                Text = "City",
                Location = new Point(20, 90),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            grpCustomer.Controls.Add(lblCity);
            cmbCity = new ComboBox
            {
                Location = new Point(150, 86),
                Size = new Size(270, 28),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbCity.Items.AddRange(new object[]
            {
                "Dhaka", "Cox's Bazar", "Sylhet", "Chattogram", "Khulna",
                "Rajshahi", "Barishal", "Rangpur", "Mymensingh", "Cumilla"
            });
            cmbCity.SelectedIndex = 0;
            grpCustomer.Controls.Add(cmbCity);

            Button btnRegister = Ui.AddButton(this, "Register", 60, 636, 212);
            btnRegister.Click += btnRegister_Click;

            Button btnCancel = Ui.AddButton(this, "Cancel", 288, 636, 212, primary: false);
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            Ui.AddNote(this,
                "Customers can log in immediately. Owner accounts stay " +
                "Pending until the Admin approves them.",
                60, 690, 440, 52);

            UpdateCustomerGroup();
        }

        private void UpdateCustomerGroup()
        {
            grpCustomer.Enabled = cmbRole.Text == "Customer";
        }

        private bool ValidateInputs()
        {
            bool valid = true;
            errorProvider.Clear();

            if (Validator.IsEmpty(txtFullName.Text))
            {
                errorProvider.SetError(txtFullName, "Full name is required.");
                valid = false;
            }
            if (Validator.IsEmpty(txtUsername.Text))
            {
                errorProvider.SetError(txtUsername, "Username is required.");
                valid = false;
            }
            if (!Validator.IsValidEmail(txtEmail.Text))
            {
                errorProvider.SetError(txtEmail, "Enter a valid email address.");
                valid = false;
            }
            if (txtPassword.Text.Length < 4)
            {
                errorProvider.SetError(txtPassword, "Password must be at least 4 characters.");
                valid = false;
            }
            if (txtConfirmPassword.Text != txtPassword.Text)
            {
                errorProvider.SetError(txtConfirmPassword, "Passwords do not match.");
                valid = false;
            }
            if (cmbRole.Text == "Customer" && !Validator.IsValidPhone(txtPhone.Text))
            {
                errorProvider.SetError(txtPhone, "Enter an 11-digit mobile number starting with 01.");
                valid = false;
            }
            return valid;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            try
            {
                string username = txtUsername.Text.Trim();
                if (userRepository.UsernameExists(username))
                {
                    errorProvider.SetError(txtUsername, "This username is already taken.");
                    return;
                }
                if (userRepository.EmailExists(txtEmail.Text.Trim()))
                {
                    errorProvider.SetError(txtEmail, "This email is already registered.");
                    return;
                }
                if (cmbRole.Text == "Customer" &&
                    userRepository.PhoneExists(txtPhone.Text.Trim()))
                {
                    errorProvider.SetError(txtPhone, "This phone number is already registered.");
                    return;
                }

                bool isOwner = cmbRole.Text == "Owner";
                userRepository.Register(
                    txtFullName.Text.Trim(), username, txtPassword.Text,
                    txtEmail.Text.Trim(), cmbRole.Text,
                    isOwner ? null : txtPhone.Text.Trim(),
                    isOwner ? null : cmbCity.Text);

                string message = isOwner
                    ? "Account created. The Admin must approve your account " +
                      "before you can log in."
                    : "Account created. You can log in now.";
                MessageBox.Show(message, "Registration successful",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                RegisteredUsername = username;
                DialogResult = DialogResult.OK;   // closes the dialog
                Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
