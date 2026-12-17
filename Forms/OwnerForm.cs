using System;
using System.Windows.Forms;
using Pharmacy.Models;

namespace Pharmacy.Forms
{
    /// <summary>
    /// Owner dashboard. Medicine management for the pharmacy owner comes in the
    /// next labs; Lab 09 proves the role-based login and logout.
    /// </summary>
    public class OwnerForm : Form
    {
        public OwnerForm(Owner owner)
        {
            Ui.Setup(this, "Owner Dashboard", 640, 480, Ui.Owner);

            Ui.AddLabel(this, "Welcome, " + owner.FullName + "!", 40, 84, 560, bold: true);
            Ui.AddLabel(this, "Username: " + owner.Username, 40, 128, 560);
            Ui.AddLabel(this, "Email: " + owner.Email, 40, 158, 560);
            Ui.AddLabel(this, "Role: Owner   |   Status: Active (approved by Admin)", 40, 188, 560);

            Ui.AddNote(this,
                "Your owner account is approved and active. " +
                "Managing your pharmacy medicines will be added in the next labs.",
                40, 236, 560, 56);

            Button btnLogout = Ui.AddButton(this, "Logout", 40, 320, 200, primary: false);
            btnLogout.Click += (s, e) => Close();   // back to the login form
        }
    }
}
