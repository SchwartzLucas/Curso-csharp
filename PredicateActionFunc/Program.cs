using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PredicateActionFunc.Entities;

namespace PredicateActionFunc {
    internal class Program {
        static void Main(string[] args) {

            List<Product> list = new List<Product>();


            list.Add(new Product("TV", 900.00));
            list.Add(new Product("Notebook", 1200.00));
            list.Add(new Product("Tablet", 450.00));
            list.Add(new Product("Mouse", 70.00));
            list.Add(new Product("Headset", 50.00));
            list.Sort((p1, p2) => p1.Name.ToUpper().CompareTo(p2.Name.ToUpper()));

            //Func<Product, string> func = p => p.Name.ToUpper();


            List<string> names = list.Select(p => p.Name.ToUpper()).ToList();


            foreach (string p in names) {
                Console.WriteLine(p);
            }

            Action<Product> act = p => { p.Price += p.Price * 0.1; }; // action é void

            
            list.ForEach(act);

            //list.RemoveAll(ProductTest);

            foreach (Product p in list) {
                Console.WriteLine(p);
            }



        }
        public static bool ProductTest(Product p) {
            return p.Price >= 100.0;
        }
        
        static void UpdatePrice(Product p) {
             p.Price += p.Price * 0.1;
        }

        static string NameUpper(Product p) {
            return p.Name.ToUpper();
        }
    
    }
}
