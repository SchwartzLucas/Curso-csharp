using ExercicioEnumComp.Entities;
using ExercicioEnumComp.Entities.Enums;
using System.Globalization;

namespace ExercicioEnumComp {
    class Program {
        static void Main(string[] args) {


            Console.WriteLine("Enter Client data:");
            Console.Write("Nome: ");
            string Name = Console.ReadLine();
            Console.Write("Email: ");
            string Email = Console.ReadLine();
            Console.Write("Birth date (DD/MM/YYYY): ");
            string date = Console.ReadLine();
            DateTime BirthDate = DateTime.ParseExact(date, "dd/MM/yyyy", CultureInfo.InvariantCulture);

            Console.WriteLine("Enter order data:");
            Console.Write("Status: ");
            OrderStatus os = Enum.Parse<OrderStatus>(Console.ReadLine());
            Console.Write("How many items to this order? ");
            int orders = int.Parse(Console.ReadLine());

            Client client = new Client(Name, Email, BirthDate);
            Order order = new Order(DateTime.Now, os, client);


            for(int i = 1; i <= orders; i++) {
                Console.WriteLine($"Enter #{i} item data:");
                Console.Write("Product name:");
                string PName = Console.ReadLine();
                Console.Write("Product price: ");
                double Price = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                
                Product product = new Product(PName, Price);
                
                Console.Write("Quantity: ");
                int Quantity = int.Parse(Console.ReadLine());
            
                OrderItem item = new OrderItem(Quantity, Price, product);
            
                order.AddItem(item);
            
            }

            Console.WriteLine(order);




        }
    }
}