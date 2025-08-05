using System;
using System.Collections.Generic;
using System.ComponentModel.Design.Serialization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GenericsOne.Entities;

namespace GenericsOne {
    internal class Program {
        static void Main(string[] args) {

            PrintService<string> printService = new PrintService<string>();
            

            Console.Write("How many values? ");
            int numbers = int.Parse(Console.ReadLine());

            for (int i = 0; i < numbers; i++) {
                string values = Console.ReadLine();
                printService.AddValue(values);

            }

            printService.Print();
            Console.WriteLine($"First: {printService.First()}");

        }
    }
}
