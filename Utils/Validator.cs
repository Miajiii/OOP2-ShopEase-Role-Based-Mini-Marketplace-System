using System.Text.RegularExpressions;

namespace ShopEase.Utils
{
    /// <summary>Input validation helpers for Login and Registration forms.</summary>
    public static class Validator
    {
        public static bool IsEmpty(string text)
        {
            return string.IsNullOrWhiteSpace(text);
        }

        public static bool IsValidUsername(string username)
        {
            if (IsEmpty(username)) return false;
            return Regex.IsMatch(username.Trim(), @"^[a-zA-Z0-9_]{3,30}$");
        }

        public static bool IsValidEmail(string email)
        {
            if (IsEmpty(email)) return false;
            return Regex.IsMatch(email.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        public static bool IsValidPhone(string phone)
        {
            if (IsEmpty(phone)) return false;
            return Regex.IsMatch(phone.Trim(), @"^01[0-9]{9}$|^[0-9+\-]{7,15}$");
        }
    }
}
