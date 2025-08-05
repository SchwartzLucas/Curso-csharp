using System;
using System.Collections.Generic;

namespace Lsit {
    class Programm {
        static void Main(string[] args) {
            List<string> list = new List<string>();

            list.Add("Lucas");
            list.Add("Alex");
            list.Add("BOB");
            list.Add("ANNA");

            list.Insert(2, "Marco");

            foreach (string x in list) {
                Console.WriteLine(x);
            }

            Console.WriteLine($"list count: {list.Count}");
            string s = list.Find(x => x[0] == 'A'); //Expressao Lambda

            Console.WriteLine($"First 'A': {s}");

            string s2 = list.FindLast(x => x[0] == 'A');
            Console.WriteLine($"Last 'A': {s2}");

            int pos1 = list.FindIndex(x => x[0] == 'A');
            Console.WriteLine($"Index of first 'A': {pos1}");
            
            int pos2 = list.FindLastIndex(x => x[0] == 'A');
            Console.WriteLine($"Index of last 'A': {pos2}");

            list.RemoveRange(1, 2);
            Console.WriteLine("------------");
            foreach (string x in list) {
                Console.WriteLine(x);
            }

            Console.WriteLine("______________________________");

            List<string> filter = list.FindAll(x => x.Length == 5);
            foreach(string x in filter) {
                Console.WriteLine(x);
            }

            list.Remove("Alex");
            Console.WriteLine("------------");

            foreach (string x in list) {
                Console.WriteLine(x);
            }

            list.RemoveAll(x => x[0] == 'M');
            Console.WriteLine("------------");

            foreach (string x in list) {
                Console.WriteLine(x);
            }

            list.RemoveAt(2);
            Console.WriteLine("------------");
            foreach (string x in list) {
                Console.WriteLine(x);
            }

            
        }


    }
}

