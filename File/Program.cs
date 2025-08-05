using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace File {
    internal class Program {
        static void Main(string[] args) {

            string sourcePath = @"c:\temp\file1.txt"; // onde esta o arquivo
            string targetPath = @"c:\temp\file2.txt"; // para onde vai o novo arquivo 

            try {
                FileInfo fileInfo = new FileInfo(sourcePath);
                fileInfo.CopyTo(targetPath);
            }catch(IOException e) {
                Console.WriteLine($"An error occurred \n{e.Message}");
            }

        }
    }
}
