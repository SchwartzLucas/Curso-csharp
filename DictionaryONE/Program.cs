using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DictionaryONE {
    internal class Program {
        static void Main(string[] args) {

            Dictionary<string, string> keys = new Dictionary<string, string>();
            try {
                keys["user"] = "maria";
                keys["email"] = "maria@gmail.com";
                keys["phone"] = "997298233";
                keys["phone"] = "88352280"; // vai sobrescrever porque não aceita repetições

                Console.WriteLine(keys["email"]);
                Console.WriteLine(keys["phone"]);

                Console.WriteLine($"Size: {keys.Count}");

                Console.WriteLine("All keys:");

                foreach(KeyValuePair<string, string> key in keys) {
                    Console.WriteLine($"{key.Key}: {key.Value}");
                }

                keys.Remove("email");

                Console.WriteLine(keys["email"]);

            }catch (Exception e) {
                Console.WriteLine(e.Message);
            }
            }
    }
}
