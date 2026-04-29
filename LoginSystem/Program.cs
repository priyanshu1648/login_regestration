using LoginSystem.Forms;
using LoginSystem.Services;

// This is the entry point of the application
// C# starts executing from here

namespace LoginSystem
{
    static class Program
    {
        [STAThread]  // Required for Windows Forms applications
        static void Main()
        {
            // Enable modern Windows visual styles
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Create ONE shared UserService — all forms use the same instance
            // This ensures registered users persist across forms
            var userService = new UserService();

            // Start the app by showing the Login form
            Application.Run(new LoginForm(userService));
        }
    }
}
