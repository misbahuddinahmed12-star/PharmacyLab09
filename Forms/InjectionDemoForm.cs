using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using Pharmacy.Data;
using Pharmacy.Utils;

namespace Pharmacy.Forms
{
    /// <summary>
    /// SQL injection demo (Lab 09, section 9.8).
    /// The UNSAFE button glues the username into the SQL text, so the
    /// input  admin' --  comments out the password check and logs the
    /// attacker in as Admin. The SAFE button uses @parameters, so the
    /// same input is just a strange username that does not exist.
    /// The real login form always uses the safe version.
    /// </summary>
    public class InjectionDemoForm : Form
    {
        private readonly TextBox txtUsername;
        private readonly TextBox txtPassword;
        private readonly TextBox txtSql;
        private readonly Label lblResult;

        public InjectionDemoForm()
        {
            Ui.Setup(this, "SQL Injection Demo", 760, 640, Ui.Danger);

            Ui.AddLabel(this, "Username (try the attack input below)", 40, 72, 680, bold: true);
            txtUsername = Ui.AddTextBox(this, 40, 96, 680);
            txtUsername.Text = "admin' --";

            Ui.AddLabel(this, "Password (anything)", 40, 140, 680, bold: true);
            txtPassword = Ui.AddTextBox(this, 40, 164, 680);
            txtPassword.Text = "wrongpassword";

            Button btnUnsafe = Ui.AddButton(this, "Unsafe Login (concatenated SQL)", 40, 212, 332);
            btnUnsafe.BackColor = Ui.Danger;
            btnUnsafe.FlatAppearance.BorderColor = Ui.Danger;
            btnUnsafe.Click += btnUnsafe_Click;

            Button btnSafe = Ui.AddButton(this, "Safe Login (parameters)", 388, 212, 332);
            btnSafe.Click += btnSafe_Click;

            Ui.AddLabel(this, "SQL sent to the server:", 40, 268, 680, bold: true);
            txtSql = new TextBox
            {
                Location = new Point(40, 294),
                Size = new Size(680, 110),
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                BackColor = Color.FromArgb(245, 245, 245),
                Font = new Font("Consolas", 10F)
            };
            Controls.Add(txtSql);

            lblResult = Ui.AddLabel(this, "", 40, 420, 680, bold: true);

            Ui.AddNote(this,
                "Why it works: the quote ' closes the username text early and " +
                "-- starts an SQL comment, so the password check is switched off. " +
                "With @parameters the SQL text never changes, so the attack fails. " +
                "Every query in this project uses parameters.",
                40, 478, 680, 84);

            Button btnClose = Ui.AddButton(this, "Close", 560, 578, 160, primary: false);
            btnClose.Click += (s, e) => Close();
        }

        // WRONG on purpose: the user's text is glued INTO the SQL command.
        private void btnUnsafe_Click(object sender, EventArgs e)
        {
            string sql = "SELECT FullName, Role FROM Users WHERE Username = '" +
                         txtUsername.Text + "' AND PasswordHash = '" +
                         PasswordHasher.Hash(txtPassword.Text) + "'";
            txtSql.Text = sql;
            RunDemo(sql, null, isUnsafe: true);
        }

        // CORRECT: the SQL text is fixed; input travels as parameters.
        private void btnSafe_Click(object sender, EventArgs e)
        {
            string sql = "SELECT FullName, Role FROM Users " +
                         "WHERE Username = @username AND PasswordHash = @hash";
            txtSql.Text = sql + "\r\n@username = " + txtUsername.Text +
                          "\r\n@hash = " + PasswordHasher.Hash(txtPassword.Text);
            RunDemo(sql, new[]
            {
                new SqlParameter("@username", txtUsername.Text),
                new SqlParameter("@hash", PasswordHasher.Hash(txtPassword.Text))
            }, isUnsafe: false);
        }

        private void RunDemo(string sql, SqlParameter[] parameters, bool isUnsafe)
        {
            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            lblResult.ForeColor = isUnsafe ? Ui.Danger : Ui.Owner;
                            lblResult.Text = "Logged in as " + reader["FullName"] +
                                             " (" + reader["Role"] + ")" +
                                             (isUnsafe
                                                 ? " — password check bypassed!"
                                                 : " — correct username and password.");
                        }
                        else
                        {
                            lblResult.ForeColor = Ui.Owner;
                            lblResult.Text = "Login refused: wrong username or password.";
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                lblResult.ForeColor = Ui.Danger;
                lblResult.Text = "Database error: " + ex.Message;
            }
        }
    }
}
