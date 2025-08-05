using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Heranca.Entities {
    // classes abstratas nao podem ser instanciadas no programa principal
    abstract class Account { 

        public int Number { get; private set; }
        public string Holder { get; private set; }
        // protected permite alterar a variavel somente na classe ou nas subclasses Ex: na subclasse BusinessAccount, mas no programa principal nao
        public double Balance { get; protected set; }

        public Account() { }
        public Account(int number, string holder, double balance) {
            Number = number;
            Holder = holder;
            Balance = balance;
        }
        // para dizer que um metodo pode ser sobrescrevido ou sobreposto em outra classe utilizamos a palavra "virtual",
        // assim podendo usar o override na class SavingsAccount por exemplo
        public virtual void WithDraw(double amount) {
            Balance -= amount + 5.0;
        }

        public void Deposit(double amount) {
            Balance += amount;
        }

    }
}
