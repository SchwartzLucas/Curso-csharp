using System.Globalization;
using System.Security;

namespace Course {
    class Program {
        public static void Main(string[] args) {

            Console.Write("How many rooms will be rented?");
            int n = int.Parse(Console.ReadLine());

            Room[] vect = new Room[n];

            for (int i = 0; i < n; i++) {
                Console.Write("Name: ");
                string name = Console.ReadLine();
                Console.Write("Email: ");
                string email = Console.ReadLine();
                Console.Write("Room: ");
                int room = int.Parse(Console.ReadLine());

                vect[i] = new Room { Name = name, Email = email, Id = room };
            }

            Console.WriteLine("Busy rooms:");
            for (int i = 0;i < n;i++) {
                Console.WriteLine(vect[i]);
            }

        }
    }
}