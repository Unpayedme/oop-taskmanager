using System;
using System.IO;
using System.Threading; // Needed for Thread.Sleep

namespace TaskTrackerSystem
{
    public class User
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string UserID { get; set; }
    }

    public class AuthSystem
    {
        private const string FILE_PATH = "accounts.txt";

        public AuthSystem()
        {
            if (!File.Exists(FILE_PATH)) File.Create(FILE_PATH).Close();
        }

        public void Register()
        {
            Console.WriteLine("\n--- REGISTER NEW ACCOUNT ---");
            
            Console.Write("Enter Username: ");
            string user = Console.ReadLine() ?? "";
            Thread.Sleep(500); // Process input...

            // Validation: Check if taken
            if (CheckIfUserExists(user))
            {
                Console.WriteLine("Error: Username already taken!");
                return;
            }

            Console.Write("Enter Password: ");
            string pass = Console.ReadLine() ?? "";
            Thread.Sleep(500); // Process input...
            
            string uid = Guid.NewGuid().ToString().Substring(0, 5);
            string line = $"{user}|{pass}|{uid}\n";
            File.AppendAllText(FILE_PATH, line);
            
            Console.WriteLine("Registration Successful! Please Login.");
        }

        public User Login()
        {
            Console.WriteLine("\n--- LOGIN ---");
            
            Console.Write("Username: ");
            string inputUser = Console.ReadLine() ?? "";
            Thread.Sleep(500); // Simulate "Searching database..."

            // --- VALIDATION STEP 1: DOES ACCOUNT EXIST? ---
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

            if (!userExists)
            {
                // This is the specific error you wanted
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error: The account '{inputUser}' is not created yet.");
                Console.ResetColor();
                return null;
            }

            // --- STEP 2: CHECK PASSWORD ---
            Console.Write("Password: ");
            string inputPass = Console.ReadLine() ?? "";
            Thread.Sleep(500); // Simulate "Verifying password..."

            if (inputPass == foundPassword)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Login Successful! Loading data...");
                Console.ResetColor();
                Thread.Sleep(500); 
                return new User { Username = inputUser, UserID = foundID };
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error: Incorrect Password.");
                Console.ResetColor();
                return null;
            }
        }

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