using Heranca.Entities;
using System.Globalization;
using System.Security.Principal;

namespace Heranca {
    class Program {
        public static void Main(string[] args) {
        /*
            Account acc = new Account(1001, "alex", 0.0);
            BusinessAccount bcc = new BusinessAccount(1002, "maria", 0.0, 500);

            // UPCASTING (Subclasse para superclasse)

            Account acc1 = bcc;
            Account acc2 = new BusinessAccount(1003, "Lucas", 0.0, 200.00);
            Account acc3 = new SavingsAccount(1004, "nati", 0.0, 0.01);


            // DOWNCASTING (superclasse para subclasse) usando somente como necessario e testar se realmente e para a variavel que eu quero

            // como acc2 esta em uma variavel Account utilizo o as para modificar/converter o tipo da variavel acc2 para BusinessAccount
            BusinessAccount acc4 = acc2 as BusinessAccount;
            //  BusinessAccount acc4 = (BusinessAccount)acc2; isso tambem funciona 

            acc4.Loan(100.0);

            // BusinessAccount acc5 = (BusinessAccount)acc3;

            // testando se acc3 e uma instancia de Business account
            if (acc3 is BusinessAccount) {
                BusinessAccount acc5 = acc3 as BusinessAccount;
                acc5.Loan(200.0);
                Console.WriteLine("Loan!");
            }

            if (acc3 is SavingsAccount) {
                SavingsAccount acc5 = acc3 as SavingsAccount;
                acc5.UpdateBalance();
                Console.WriteLine("Uptadated!");
            }

            // o casting normalmente e feito com (Tipo/classe)variavel, mas pode se usar "as" para fazer isso ex acc5 = acc3 as BusinessAccount
            Account acc1 = new Account(1001, "Alex", 500.0);
            Account acc2 = new SavingsAccount(1002, "Ana", 500.0, 0.01);

            acc1.WithDraw(10.0);
            acc2.WithDraw(10.0);

            Console.WriteLine(acc1.Balance);
            Console.WriteLine(acc2.Balance);
        */

            List<Account> accounts = new List<Account>();
            accounts.Add(new SavingsAccount(1001, "Lucas", 500.0, 0.01));
            accounts.Add(new BusinessAccount(1002, "Alex", 500.0, 400.0));
            accounts.Add(new SavingsAccount(1003, "Nati", 500.0, 0.01));
            accounts.Add(new BusinessAccount(1004, "Ana", 500.0, 500.0));

            double sum = 0;
            foreach (Account account in accounts) {
                sum += account.Balance;
            }

            Console.WriteLine($"Total Balance: {sum.ToString("F2",CultureInfo.InvariantCulture)}");

            foreach (Account account in accounts){
                account.WithDraw(10.0);
            }

            foreach (Account account in accounts) {
                Console.WriteLine($"Saldo atualizado para a conta:" +
                    $"{account.Number}," +
                    $"  Saldo: {account.Balance.ToString("F2", CultureInfo.InvariantCulture)}");
            }
            
        
        }
    }
}