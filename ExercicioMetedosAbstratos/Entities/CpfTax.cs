using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExercicioMetedosAbstratos.Entities {
    class CpfTax : Person {

        public double Health { get; set; }

        public CpfTax(string name, double rent, double health) : base(name, rent) {
            Health = health;
        }

        public override double Tax() {
            if (Rent < 20000.00) {
                return (Rent * 0.15) - (Health * 0.5);
            } else {
                return (Rent * 0.25) - (Health * 0.5);
            }
        }
    }
}
