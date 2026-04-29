namespace LoginSystem.Models
{
    // This class represents a User in our system
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";   // In real apps, NEVER store plain text passwords
        public string FullName { get; set; } = "";
        public DateTime CreatedAt { get; set; }

        // Constructor - called when creating a new User object
        public User(string username, string email, string password, string fullName)
        {
            Username = username;
            Email = email;
            Password = password;
            FullName = fullName;
            CreatedAt = DateTime.Now;
        }

        // Default constructor (needed for some operations)
        public User() { }
    }
}
