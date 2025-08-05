using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exception {
    internal class Program {
        static void Main(string[] args) {

            try {
                int n1 = int.Parse(Console.ReadLine());
                int n2 = int.Parse(Console.ReadLine());

                int result = n1 / n2;

                Console.WriteLine(result);

            }catch (DivideByZeroException){
                Console.WriteLine("Division by zero in not allowed");
            }
            catch (FormatException e ) {
                Console.WriteLine($"Format Erro! {e.Message}");
            }


        }
    }
}
