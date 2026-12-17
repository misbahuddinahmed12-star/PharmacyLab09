using System;
using System.Windows.Forms;
using Pharmacy.Models;

namespace Pharmacy.Forms
{
    /// <summary>
    /// Customer dashboard. Browsing and ordering medicines comes in the
    /// next labs; Lab 09 proves the role-based login and logout.
    /// </summary>
    public class CustomerForm : Form
    {
        public CustomerForm(Customer customer)
        {
            Ui.Setup(this, "Customer Dashboard", 640, 480, Ui.Customer);

            Ui.AddLabel(this, "Welcome, " + customer.FullName + "!", 40, 84, 560, bold: true);
            Ui.AddLabel(this, "Username: " + customer.Username, 40, 128, 560);
            Ui.AddLabel(this, "Email: " + customer.Email, 40, 158, 560);
            Ui.AddLabel(this, "Phone: " + customer.PhoneNumber, 40, 188, 560);
            Ui.AddLabel(this, "City: " + customer.City, 40, 218, 560);
            Ui.AddLabel(this, "Role: Customer   |   Status: Active", 40, 248, 560);

            Ui.AddNote(this,
                "Your customer account is active. Browsing, searching and " +
                "ordering medicines will be added in the next labs.",
                40, 296, 560, 56);

            Button btnLogout = Ui.AddButton(this, "Logout", 40, 380, 200, primary: false);
            btnLogout.Click += (s, e) => Close();   // back to the login form
        }
    }
}
