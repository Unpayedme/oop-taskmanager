using System;
using System.IO; // Used for File Handling
using System.Threading; 

namespace TaskTrackerSystem
{
    // Class: User
    // Purpose: A simple object to store the currently logged-in user's info
    public class User
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string UserID { get; set; }
    }

    // Class: AuthSystem
    // Purpose: Manages reading/writing to accounts.txt
    public class AuthSystem
    {
        private const string FILE_PATH = "accounts.txt";

        // Constructor: Creates the file if it doesn't exist
        public AuthSystem()
        {
            if (!File.Exists(FILE_PATH)) File.Create(FILE_PATH).Close();
        }

        // Function: Register
        // Purpose: Creates a new user account
        public void Register()
        {
            Console.WriteLine("\n          --- REGISTER NEW ACCOUNT ---");
            
            Console.Write("          Enter Username: ");
            string user = Console.ReadLine() ?? "";
            Thread.Sleep(500); 

            // Validation: Check if username is taken
            if (CheckIfUserExists(user))
            {
                Console.WriteLine("          Error: Username already taken!");
                return;
            }

            Console.Write("          Enter Password: ");
            string pass = Console.ReadLine() ?? "";
            Thread.Sleep(500); 
            
            // Generate a unique ID for the user
            string uid = Guid.NewGuid().ToString().Substring(0, 5);
            string line = $"{user}|{pass}|{uid}\n";
            
            // Append to file
            File.AppendAllText(FILE_PATH, line);
            
            Console.WriteLine("          Registration Successful! Please Login.");
        }

        // Function: Login
        // Purpose: Authenticates the user
        public User Login()
        {
            Console.WriteLine("\n          --- LOGIN ---");
            
            Console.Write("          Username: ");
            string inputUser = Console.ReadLine() ?? "";
            Thread.Sleep(500); 

            // Read all accounts to verify username
            string[] lines = File.ReadAllLines(FILE_PATH);
            string foundPassword = null;
            string foundID = null;
            bool userExists = false;

            foreach (string line in lines)
            {
                string[] parts = line.Split('|');
                if (parts[0] == inputUser)
                {
                    userExists = true;
                    foundPassword = parts[1];
                    foundID = parts[2];
                    break;
                }
            }

            // Validation: Account does not exist
            if (!userExists)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"          Error: The account '{inputUser}' is not created yet.");
                Console.ResetColor();
                return null;
            }

            Console.Write("          Password: ");
            string inputPass = Console.ReadLine() ?? "";
            Thread.Sleep(500); 

            // Validation: Check password
            if (inputPass == foundPassword)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("          Login Successful! Loading data...");
                Console.ResetColor();
                Thread.Sleep(500); 
                return new User { Username = inputUser, UserID = foundID };
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("          Error: Incorrect Password.");
                Console.ResetColor();
                return null;
            }
        }

        // Function: CheckIfUserExists
        // Purpose: Helper method to prevent duplicate usernames
        private bool CheckIfUserExists(string username)
        {
            string[] lines = File.ReadAllLines(FILE_PATH);
            foreach (string line in lines)
            {
                string[] parts = line.Split('|');
                if (parts[0] == username) return true;
            }
            return false;
        }
    }
}