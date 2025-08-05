using GenericsRestrissions.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;
using System.Threading.Tasks;

namespace GenericsRestrissions {
    internal class Program {
        static void Main(string[] args) {

            List<Product> list = new List<Product>();

            Console.Write("Enter N: ");
            int n = int.Parse(Console.ReadLine());

            for(int i=0; i < n; i++) {
                string[] vect = Console.ReadLine().Split(',');
                string name = vect[0];
                double price = double.Parse(vect[1], CultureInfo.InvariantCulture);

                list.Add(new Product(name, price));
            }

            calculationService calculationService = new calculationService();

            Product max = calculationService.Max(list);

            Console.WriteLine($"MAX: {max}");

        }
    }
}
