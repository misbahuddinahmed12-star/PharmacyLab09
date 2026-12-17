using System.Windows.Forms;
using Pharmacy.Forms;

namespace Pharmacy.Models
{
    /// <summary>
    /// Base class for every kind of user. It is abstract: nobody is
    /// "just a User", they are always an Admin, an Owner or a Customer.
    /// </summary>
    public abstract class User
    {
        public int UserId { get; private set; }
        public string FullName { get; private set; }
        public string Username { get; private set; }
        public string Email { get; private set; }

        // Each child class says which role it is.
        public abstract string Role { get; }

        protected User(int userId, string fullName, string username, string email)
        {
            UserId = userId;
            FullName = fullName;
            Username = username;
            Email = email;
        }

        // Polymorphism: every role opens its own home screen (dashboard),
        // so the login form needs no if-else chain on the role string.
        public abstract Form CreateDashboard();

        public override string ToString()
        {
            return FullName + " (" + Role + ")";
        }
    }

    public class Admin : User
    {
        public Admin(int id, string name, string username, string email)
            : base(id, name, username, email) { }

        public override string Role { get { return "Admin"; } }

        public override Form CreateDashboard()
        {
            return new AdminForm(this);
        }
    }

    public class Owner : User
    {
        public Owner(int id, string name, string username, string email)
            : base(id, name, username, email) { }

        public override string Role { get { return "Owner"; } }

        public override Form CreateDashboard()
        {
            return new OwnerForm(this);
        }
    }

    public class Customer : User
    {
        public string PhoneNumber { get; private set; }
        public string City { get; private set; }

        public Customer(int id, string name, string username, string email,
                        string phoneNumber, string city)
            : base(id, name, username, email)
        {
            PhoneNumber = phoneNumber;
            City = city;
        }

        public override string Role { get { return "Customer"; } }

        public override Form CreateDashboard()
        {
            return new CustomerForm(this);
        }
    }
}
