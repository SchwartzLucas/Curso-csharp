using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListEx1 {
    class Employe {

        public  int Id { get; set; }
        public  string Name { get; set; }
        public double Salary { get; set; }

        public Employe(int id, string name, double salary) {
            Id = id;
            Name = name;
            Salary = salary;
        }


        public void increaseSalary(double percentage) {
            Salary += (percentage / 100) * Salary;
        }

        public override string ToString() {
            return $"{Id}, {Name}, {Salary.ToString("F2", CultureInfo.InvariantCulture)}";
        }
    }
}
