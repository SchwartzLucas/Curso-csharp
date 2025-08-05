using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Runtime.CompilerServices;

namespace FileClass {
    internal class Program {
        static void Main(string[] args) {
           
            string sourcePath = @"c:\temp\file1.txt"; // onde esta o arquivo
            string targetPath = @"c:\temp\file2.txt"; // para onde vai o novo arquivo 

            try {
                FileInfo fileInfo = new FileInfo(sourcePath); // criando e instanciando um Fileinfo e passando o arquivo no "sourcePath"
                fileInfo.CopyTo(targetPath); // copiando o conteudo da variavel sourcePath, copiando tudo nele e colocando em outro "targetPath"

                string[] lines = File.ReadAllLines(sourcePath);
                foreach (string line in lines) {
                    Console.WriteLine(line);
                }

            } catch (IOException e) {
                Console.WriteLine($"An error occurred \n{e.Message}");
            }

        }
    }
}
