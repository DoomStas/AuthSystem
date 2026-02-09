namespace AuthSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            AuthService authService = new AuthService();

            while (true)
            {
                Console.WriteLine("1. Register");
                Console.WriteLine("2. Login");
                Console.WriteLine("3. Change Password");
                Console.WriteLine("4. Exit");
                Console.WriteLine("Select an option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Register(authService);
                        break;
                    case "2":
                        Login(authService);
                        break;
                    case "3":
                        ChangePassword(authService);
                        break;
                    case "4":
                        return;
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;

                }
            }
        }
        static void Register(AuthService authService)
        {
            Console.WriteLine("Enter email: ");
            string email = Console.ReadLine();
            Console.WriteLine("Enter password: ");
            string password = Console.ReadLine();
            Console.WriteLine("Enter name: ");
            string name = Console.ReadLine();
            if (authService.Register(email, password, name))
            {
                Console.WriteLine("Registration successful.");
            }
            else
            {
                Console.WriteLine("Email already exists. Registration failed.");
            }
        }
        static void ChangePassword(AuthService authService)
        {
            Console.WriteLine("Enter email: ");
            string email = Console.ReadLine();
            Console.WriteLine("Enter old password: ");
            string oldPassword = Console.ReadLine();
            Console.WriteLine("Enter new password: ");
            string newPassword = Console.ReadLine();
            if (authService.ChangePassword(email, oldPassword, newPassword))
            {
                Console.WriteLine("Password changed successfully.");
            }
            else
            {
                Console.WriteLine("Invalid email or password. Password change failed.");
            }
        }
        static void Login(AuthService authService)
        {
            Console.WriteLine("Enter email: ");
            string email = Console.ReadLine();
            Console.WriteLine("Enter password: ");
            string password = Console.ReadLine();
            User user = authService.Login(email, password);
            if (user != null)
            {
                Console.WriteLine($"Welcome, {user.Name}!");
            }
            else
            {
                Console.WriteLine("Invalid email or password. Login failed.");
            }
        }
    }
}
