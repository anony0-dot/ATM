namespace ATM;

public class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        var accountService = new AccountService();
        var loanService = new LoanService();
        var menu = new Menu(accountService, loanService);

        var accounts = accountService.LoadAccounts();

        Console.WriteLine("=== ATM system ===");

        while (true)
        {
            Console.WriteLine("\n1)Register 2) Login 3) Logout");
            Console.Write("choose: ");
            string cmd = Console.ReadLine();

            if (cmd == "1")
                accountService.Register(accounts);
            else if (cmd == "2")
            {
                string user = accountService.Login(accounts);
                if (user != null)
                {
                    if (accounts[user].Role == "admin")
                        menu.AdminMenu(accounts);
                    else
                        menu.ClientMenu(accounts, user);
                }
            }
            else
                break;
        }
    }
}