using System.Text.RegularExpressions;

namespace Pharmacy.Utils
{
    /// <summary>Small input-validation helpers used by the forms.</summary>
    public static class Validator
    {
        public static bool IsEmpty(string text)
        {
            return string.IsNullOrWhiteSpace(text);
        }

        public static bool IsValidEmail(string email)
        {
            if (IsEmpty(email)) return false;
            return Regex.IsMatch(email.Trim(),
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        // Bangladeshi mobile number: 11 digits starting with 01.
        public static bool IsValidPhone(string phone)
        {
            if (IsEmpty(phone)) return false;
            return Regex.IsMatch(phone.Trim(), @"^01[0-9]{9}$");
        }
    }
}
