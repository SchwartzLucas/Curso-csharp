using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using ExercicioMetedosAbstratos.Entities;

namespace ExercicioMetedosAbstratos {
    class Program {
        static void Main(string[] args) {

            Console.Write("Enter the number of tax payers: ");
            int n = int.Parse(Console.ReadLine());

            List<Person> list = new List<Person>();

            for (int i = 1; i <= n; i++) {

                Console.WriteLine($"tax payer {i} data:");
                Console.Write("Individual or company (c/i)? ");
                char ch = char.Parse(Console.ReadLine());
                Console.Write("Name:");
                string name = Console.ReadLine();
                Console.Write("Anual income: ");
                double rent = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

                if (ch == 'i') {
                    Console.Write("Health expenditures: ");
                    double health = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

                    list.Add(new CpfTax(name, rent, health));
                } else if (ch == 'c') {
                    Console.Write("Number of employes: ");
                    int employes = int.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

                    list.Add(new CnpjTax(name, rent, employes));
                }
            }
            Console.WriteLine();
            Console.WriteLine("TAXES PAID:");
            foreach (Person person in list) {
                Console.WriteLine($"{person.Name}: ${person.Tax().ToString("F2", CultureInfo.InvariantCulture)}");
            }
        }
    }
}
