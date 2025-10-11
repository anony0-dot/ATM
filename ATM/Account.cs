
namespace ATM;

public class Account
{
    public string Username { get; }
    public string Password { get; }
    public string Role { get; }
    public double Balance { get; set; }

    public Account(string username, string password, string role, double balance)
    {
        Username = username;
        Password = password;
        Role = role;
        Balance = balance;
    }

    public override string ToString()
    {
        return $"{Username}|{Password}|{Role}|{Balance}";
    }
}
