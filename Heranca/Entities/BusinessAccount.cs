using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace Heranca.Entities {
        // esta classe esta herdando tudo que a classe Account possui (upcasting)
    class BusinessAccount : Account { 

        public double LoanLimit { get; set; }

        public BusinessAccount() { }
            // utiliza a palavra base para chamar o que ja possui do contrutor da super classe (Account)
        public BusinessAccount(int number, string holder, double balance, double loanLimit) : base(number, holder, balance) { 
            LoanLimit = loanLimit;
        }

        public void Loan(double amount) {

            if (amount <= LoanLimit) {
                Balance += amount;
            }

        }

    }
}
