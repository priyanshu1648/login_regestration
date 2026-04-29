using System.Text.RegularExpressions;

namespace LoginSystem.Utils
{
    // Helper class to validate user input
    public static class Validator
    {
        // Check if email looks valid (has @ and a dot after it)
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
        }

        // Username must be 3–20 characters, letters/numbers/underscore only
        public static bool IsValidUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username)) return false;
            if (username.Length < 3 || username.Length > 20) return false;
            string pattern = @"^[a-zA-Z0-9_]+$";
            return Regex.IsMatch(username, pattern);
        }

        // Password must be at least 6 characters
        public static bool IsValidPassword(string password)
        {
            return !string.IsNullOrWhiteSpace(password) && password.Length >= 6;
        }

        // Full name must not be empty and have at least 2 characters
        public static bool IsValidFullName(string name)
        {
            return !string.IsNullOrWhiteSpace(name) && name.Trim().Length >= 2;
        }
    }
}
