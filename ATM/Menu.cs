

namespace ATM;

public class Menu
{
    private readonly AccountService accountService;
    private readonly LoanService loanService;

    public Menu(AccountService accService, LoanService loanServ)
    {
        accountService = accService;
        loanService = loanServ;
    }

    public void ClientMenu(Dictionary<string, Account> accounts, string username)
    {
        while (true)
        {
            Console.WriteLine("\n1) Balance 2) Deposit 3) Withdrawal 4) Loan Request 5) Exit");
            Console.Write("choose: ");
            string choice = Console.ReadLine();

            if (choice == "1")
                Console.WriteLine($"Balance : {accounts[username].Balance}");
            else if (choice == "2")
            {
                Console.Write("Amount: ");
                double amt = double.Parse(Console.ReadLine());
                accounts[username].Balance += amt;
                accountService.SaveAccounts(accounts);
                Console.WriteLine("Amount added!");
            }
            else if (choice == "3")
            {
                Console.Write("Amount: ");
                double amt = double.Parse(Console.ReadLine());
                if (amt > accounts[username].Balance)
                    Console.WriteLine("Insufficient amount.");
                else
                {
                    accounts[username].Balance -= amt;
                    accountService.SaveAccounts(accounts);
                    Console.WriteLine("Money withdrawn!");
                }
            }
            else if (choice == "4")
            {
                loanService.AddLoanRequest(username);
            }
            else break;
        }
    }

    public void AdminMenu(Dictionary<string, Account> accounts)
    {
        while (true)
        {
            Console.WriteLine("\n1) All accounts 2) Loan approval 3) Exit");
            Console.Write("choose: ");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                foreach (var acc in accounts.Values)
                    Console.WriteLine($"{acc.Username} | {acc.Role} | Balance: {acc.Balance}");
            }
            else if (choice == "2")
            {
                loanService.ApproveLoans(accounts, accountService);
            }
            else break;
        }
    }
}
