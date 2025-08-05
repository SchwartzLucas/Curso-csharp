using System.Globalization;

namespace Params {
    class Program {
        static void Main(string[] args) {

            int s1 = Calculator.Sum(4, 3, 2, 1, 3, 1, 2);
            int a = 10;
            int triple;
            Calculator.Triple(a, out triple);
            Console.WriteLine(s1);
            Console.WriteLine(triple);

            string[] vect = new string[] { "Lucas", "Nati", "BOB", "ALEX" };

            foreach (string x in vect) {
                Console.WriteLine(x);
            }
        }
    }
}