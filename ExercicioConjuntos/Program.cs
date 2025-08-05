using ExercicioConjuntos.Entities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExercicioConjuntos {
    internal class Program {
        static void Main(string[] args) {
            
            HashSet<LogRegister> set = new HashSet<LogRegister>();

            Console.Write("Enter the file full path: ");
            string path = Console.ReadLine();

            try {
                using(StreamReader sr = File.OpenText(path)) {
                    while(!sr.EndOfStream) {
                        string[] lines = sr.ReadLine().Split(' ');
                        string username = lines[0];
                        DateTime instant = DateTime.Parse(lines[1]);
                        set.Add(new LogRegister { Username = username, Instant = instant } );
                    }
                    Console.WriteLine($"Total users: {set.Count}");
                }
            }catch(IOException e) {
                Console.WriteLine(e.Message);
            }
        
        }
    }
}
