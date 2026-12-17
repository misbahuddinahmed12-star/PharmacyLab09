using Pharmacy.Models;

namespace Pharmacy.Utils
{
    /// <summary>Remembers who is logged in while the program runs.</summary>
    public static class Session
    {
        public static User CurrentUser { get; set; }

        public static void Logout()
        {
            CurrentUser = null;
        }
    }
}
