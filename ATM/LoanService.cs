
namespace ATM;

public class LoanService
{
    private const string LOAN_FILE = @"C:\\Users\\kvara\\OneDrive\\Desktop\\loan_requests.txt";

    public void AddLoanRequest(string username)
    {
        Console.Write("Loan amount: ");
        string amount = Console.ReadLine();

        using (StreamWriter sw = new StreamWriter(LOAN_FILE, true))
        {
            sw.WriteLine($"{username}|{amount}");
        }

        Console.WriteLine("Loan request has been sent to the administrator.");
    }

    public void ApproveLoans(Dictionary<string, Account> accounts, AccountService accountService)
    {
        if (!File.Exists(LOAN_FILE))
        {
            Console.WriteLine("No requirements.");
            return;
        }

        var requests = new List<string>(File.ReadAllLines(LOAN_FILE));
        if (requests.Count == 0)
        {
            Console.WriteLine("No requirements.");
            return;
        }

        for (int i = 0; i < requests.Count; i++)
        {
            var parts = requests[i].Split('|');
            if (parts.Length == 2)
                Console.WriteLine($"{i + 1}) {parts[0]} - {parts[1]}");
        }

        Console.Write("Choose which one to approve (number): ");
        if (int.TryParse(Console.ReadLine(), out int sel) && sel >= 1 && sel <= requests.Count)
        {
            var parts = requests[sel - 1].Split('|');
            string user = parts[0];
            double amt = double.Parse(parts[1]);

            if (accounts.ContainsKey(user))
            {
                accounts[user].Balance += amt;
                Console.WriteLine($"Loan approved: {user} +{amt}");
                accountService.SaveAccounts(accounts);
            }

            requests.RemoveAt(sel - 1);
            File.WriteAllLines(LOAN_FILE, requests);
        }
    }
}
