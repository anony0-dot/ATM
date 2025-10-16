
namespace ATM;

public class AccountService
{
    private const string ACCOUNTS_FILE = @"C:\Users\kvara\OneDrive\Desktop\accounts.txt";

    public Dictionary<string, Account> LoadAccounts()
    {
        var accounts = new Dictionary<string, Account>();

        if (!File.Exists(ACCOUNTS_FILE))
            File.Create(ACCOUNTS_FILE).Close();

        foreach (var line in File.ReadAllLines(ACCOUNTS_FILE))
        {
            var parts = line.Split('|');
            if (parts.Length >= 4)
            {
                string username = parts[0];
                string password = parts[1];
                string role = parts[2];
                double balance = double.Parse(parts[3]);
                accounts[username] = new Account(username, password, role, balance);
            }
        }

        return accounts;
    }

    public void SaveAccounts(Dictionary<string, Account> accounts)
    {
        using (StreamWriter sw = new StreamWriter(ACCOUNTS_FILE, false))
        {
            foreach (var acc in accounts.Values)
            {
                sw.WriteLine(acc.ToString());
            }
        }
    }

    public void Register(Dictionary<string, Account> accounts)
    {
        Console.WriteLine("=== Registration ===");
        Console.Write("Username: ");
        string username = Console.ReadLine().Trim();

        if (accounts.ContainsKey(username))
        {
            Console.WriteLine("An account with this name already exists.");
            return;
        }

        Console.Write("Password: ");
        string password = Console.ReadLine().Trim();

        Console.Write("Role (client/admin): ");
        string role = Console.ReadLine().Trim().ToLower();
        if (role != "admin") role = "client";

        accounts[username] = new Account(username, password, role, 0.0);
        SaveAccounts(accounts);

        Console.WriteLine("Registration is complete!");
    }

    public string Login(Dictionary<string, Account> accounts)
    {
        Console.Write("Username: ");
        string username = Console.ReadLine().Trim();
        Console.Write("Password: ");
        string password = Console.ReadLine().Trim();

        if (accounts.ContainsKey(username) && accounts[username].Password == password)
        {
            Console.WriteLine("Login is successful!");
            return username;
        }

        Console.WriteLine("Incorrect username or password.");
        return null;
    }
}
