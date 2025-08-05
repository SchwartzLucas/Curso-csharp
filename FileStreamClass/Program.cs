using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStreamClass {
    internal class Program {
        static void Main(string[] args) {

            string path = @"c:\temp\file1.txt";

            FileStream fs = null;
            StreamReader sr = null;

            try {
                fs = new FileStream(path, FileMode.Open);
                sr = new StreamReader(fs);
             // sr = File.OpenText(path); nao sendo necessario instanciar o fs nem dar close nele
             // while(!sr.EndoOfStream) enquanto eu nao chegar no final da stream (do arquivo) eu continuo lendo

                string line = sr.ReadLine();
                Console.WriteLine(line);

            } catch(IOException e) {

                Console.WriteLine($"An error ocurred: {e.Message}");
            } finally {

                if (fs != null) fs.Close();
                if (sr != null) sr.Close();
            }

        }
    }
}
