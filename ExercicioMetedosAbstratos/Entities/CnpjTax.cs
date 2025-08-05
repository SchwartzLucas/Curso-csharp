using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExercicioMetedosAbstratos.Entities {
    class CnpjTax : Person{

        public int Employes { get; set; }
        public CnpjTax(string name, double rent, int employes) : base(name, rent) {
            Employes = employes;
        }
        public override double Tax() {
            if (Employes > 10){    
                return Rent * 0.14;
            }
            return Rent * 0.16; 
        }

    }
}
