using ExercicioHerancaPolimorfismo.Entites;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Threading.Tasks;

namespace ExercicioHerancaPolimorfismo {
    internal class Program {
        static void Main(string[] args) {

            Console.Write("Enter the number of products: ");
            int numberOfProducts = int.Parse(Console.ReadLine());

            List<Product> products = new List<Product>();

            for (int i = 1; i <= numberOfProducts; i++) {
                Console.WriteLine($"Product #{i} data:");
                Console.Write("Commom, used or imported (c/u/i)? ");
                char question = char.Parse(Console.ReadLine());
                Console.Write("Name: ");
                string name = Console.ReadLine();
                Console.Write("Price: ");
                double price = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);


                if (question != null & question == 'c') {

                    products.Add(new Product(name, price));

                } else if (question != null && question == 'u') {

                    Console.Write("Manufacture date (DD/MM/YYYY): ");
                    DateTime date = DateTime.Parse(Console.ReadLine());

                    products.Add(new UsedProduct(name, price, date));

                } else if (question != null && question == 'i') {
                    Console.Write("Customs fee: ");
                    double fee = double.Parse((Console.ReadLine()), CultureInfo.InvariantCulture);

                    products.Add(new ImportedProduct(name, price, fee));

                }

            }
            Console.WriteLine("PRICE TAGS:");
            foreach (Product product in products) {
                Console.WriteLine(product.PriceTag());
            }


        }
    }
}
