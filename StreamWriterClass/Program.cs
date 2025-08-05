using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StreamWriterClass {
    internal class Program {
        static void Main(string[] args) {

            string path = @"c:\temp\file1.txt";
            string targetPath = @"c:\temp\file3.txt";
            try {

                string[] lines = File.ReadAllLines(path);
                using (StreamWriter sw = File.AppendText(targetPath)) {
                    foreach (string line in lines) {
                        sw.WriteLine(line.ToUpper());
                    }
                }

            } catch (IOException e) {
                Console.WriteLine($"An error ocurred: {e.Message}");
            }

        }
    }
}
