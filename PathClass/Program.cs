using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace PathClass {
    internal class Program {
        static void Main(string[] args) {


            string path = @"c:\temp\folder\file1.txt";

            Console.WriteLine($"GetDirectoryName: {Path.GetDirectoryName(path)}"); // pega o nome do diretorio -- passando o caminho do arquivo
            Console.WriteLine($"DirectorySeparatorChar: {Path.DirectorySeparatorChar}"); // mostra o separador de diretorio "\"
            Console.WriteLine($"PathSeparator: {Path.PathSeparator}"); // mostra o separador de caminho ;
            Console.WriteLine($"GetFileName: {Path.GetFileName(path)}"); // pega apenas o nome do arquivo no caminho passado
            Console.WriteLine($"GetExtension: {Path.GetExtension(path)}"); // pega o tipo de extensao do arquivo, neste caso .txt
            Console.WriteLine($"GetFileNameWithoutExtension: {Path.GetFileNameWithoutExtension(path)}"); // pega o nome do arquivo sem a extensao
            Console.WriteLine($"GetFullPath: {Path.GetFullPath(path)}"); // pega o caminho completo
            Console.WriteLine($"GetTempPath: {Path.GetTempPath()}"); // pega a pasta temp do sistema
        }
    }
}
