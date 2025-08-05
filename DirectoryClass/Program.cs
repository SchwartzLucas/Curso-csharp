using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DirectoryClass {
    internal class Program {
        static void Main(string[] args) {

            string path = @"c:\temp\folder";

            try {

               IEnumerable<string> folder = Directory.EnumerateDirectories(path, "*.*", SearchOption.AllDirectories); // listando todas as pastas do diretorio
                Console.WriteLine("Folders:");
                foreach (string item in folder) {
                    Console.WriteLine(item);
                }

                Console.WriteLine();

                IEnumerable<string> files = Directory.EnumerateFiles(path, "*.*", SearchOption.AllDirectories); // listando todas os arquivos do diretorio
                Console.WriteLine("Files:");
                foreach (string item in files) {
                    Console.WriteLine(item);
                }

                Directory.CreateDirectory(path + @"\new folder"); // criando uma nova pasta


            } catch (IOException e) {
                Console.WriteLine($"An error ocurred: {e.Message}");
            }

        }
    }
}
