using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Heranca.Entities {
    // a palavra sealed faz com que esta classe nao pode possuir subclasses, assim ela nao pode ter heranca (serve para proteger alguma regra de negocio)
    sealed class SavingsAccount : Account {

        public double InterestRate { get; set; }

        public SavingsAccount() { }

        public SavingsAccount(int number, string holder, double balance, double interestRate) : base(number, holder, balance){
            InterestRate = interestRate;
        }

        public void UpdateBalance() {
            Balance += Balance * InterestRate;
        }
        // utilizo o override para sobrescrever o metodo WithDraw que e herdado da classe "Account", fazeno com que nesta classe o seu funcionamento seja diferente
        // Isso e feito por exemplo para regras de negocio, onde contas "poupanca" nao possuem taxa para saque e contas normais possuem
        // ou a popanca possua +2.0 de taxa alem da normal. Utilizando a palavra base.
        /* 
         exemplo sem o base.WithDraw(amount) -- base seria o metodo base (o metodo inicial) 
         public override void WithDraw(double amount) {
             Balance -= amount;
         }
        */

        //Estou fazendo com que este metodo nao pode ser sobrescrito em outra subclasse
        public sealed override void WithDraw(double amount) {
            base.WithDraw(amount);
            Balance -= 2.0;
        }
    }
}
