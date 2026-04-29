using LoginSystem.Models;

namespace LoginSystem.Services
{
    // This service manages all user operations (register, login, etc.)
    // In a real app, you'd use a database instead of a List
    public class UserService
    {
        // Static list acts as our "database" — data stays while app is running
        private static List<User> _users = new List<User>();
        private static int _nextId = 1;

        // -------------------------------------------------------
        // REGISTER: Add a new user to our "database"
        // -------------------------------------------------------
        public (bool Success, string Message) Register(string username, string email, string password, string fullName)
        {
            // Check if username already taken
            if (_users.Any(u => u.Username.ToLower() == username.ToLower()))
                return (false, "Username already taken. Please choose a different one.");

            // Check if email already registered
            if (_users.Any(u => u.Email.ToLower() == email.ToLower()))
                return (false, "Email already registered. Please use a different email.");

            // Create new user and add to our list
            var newUser = new User(username, email, password, fullName);
            newUser.Id = _nextId++;
            _users.Add(newUser);

            return (true, "Registration successful! You can now log in.");
        }

        // -------------------------------------------------------
        // LOGIN: Check if credentials match a registered user
        // -------------------------------------------------------
        public (bool Success, string Message, User? User) Login(string username, string password)
        {
            // Find a user matching both username AND password
            var user = _users.FirstOrDefault(u =>
                u.Username.ToLower() == username.ToLower() &&
                u.Password == password);

            if (user == null)
                return (false, "Invalid username or password. Please try again.", null);

            return (true, $"Welcome back, {user.FullName}!", user);
        }

        // -------------------------------------------------------
        // GET ALL USERS: Useful for debugging/admin view
        // -------------------------------------------------------
        public List<User> GetAllUsers()
        {
            return _users;
        }

        // -------------------------------------------------------
        // USER COUNT: How many users are registered
        // -------------------------------------------------------
        public int GetUserCount()
        {
            return _users.Count;
        }
    }
}
