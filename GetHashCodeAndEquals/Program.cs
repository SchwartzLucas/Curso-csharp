using GetHashCodeAndEquals.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GetHashCodeAndEquals.Entites;
namespace GetHashCodeAndEquals {
    internal class Program {
        static void Main(string[] args) {


            Client a = new Client { Name = "Mria", Email = "maria@gmail.com"};
            Client b = new Client { Name = "Alex", Email = "alex@gmail.com"};

            Console.WriteLine(a.Equals(b));
            Console.WriteLine(a.GetHashCode());
            Console.WriteLine(b.GetHashCode());

            HashSet<string> set = new HashSet<string>();

            set.Add("UM");
            set.Add("DOIS");
            set.Add("TRES");

            Console.WriteLine(set.Contains("UM"));

            foreach (string s in set) {
                Console.WriteLine(s);
            }

        }
    }
}
