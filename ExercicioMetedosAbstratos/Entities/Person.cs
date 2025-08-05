using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExercicioMetedosAbstratos.Entities {
    abstract class Person {


        public string Name { get; set; }
        public double Rent { get; set; }
        public Person(string name, double rent) {
            Name = name;
            Rent = rent;
        }
        public abstract double Tax();
    }
}
