using System;
using System.Globalization;

using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Course.Entities;

namespace ExercicioArquivo {
    internal class Program {
        static void Main(string[] args) {

            Console.Write("Enter file full path: ");
            string sourceFilePath = Console.ReadLine(); // peço para o usuário digitar o caminho para o arquio que ja esta criado na pasta (c:\temp\folder\file.txt)

            try {
                string[] lines = File.ReadAllLines(sourceFilePath); // leio todas as linas do arquio om File.ReadAllLines(souceFilePath)

                string sourceFolderPath = Path.GetDirectoryName(sourceFilePath); // pego a pasta que este arquivo esta armazanado e coloco em uma variavel
                string targetFolderPath = sourceFolderPath + @"\out"; // seleciono a pasta do arquivo e aqui crio um nova variavel que sera responsável em dizer onde sera criado a nova pasta em "sourceFolderPath + @"\out""
                // seleciono o caminho da nova pasta criada e adiciona a variavel "targetFilePath" (onde o meu arquivo vai) + targetFolderPath + @"\summary.csv" que indicara onde o arquivo e o nome dele será criado
                string targetFilePath = targetFolderPath + @"\summary.csv"; 

                Directory.CreateDirectory(targetFolderPath); // crio a pasta propriamente que sera c:\temp\folder\out\

                using (StreamWriter sw = File.AppendText(targetFilePath)) { // uso o StreamWriter para escrever no arquivo 
                    foreach (string line in lines) { // para cada line em lines, entao para cada linha no vetor linhas (pegar todas as linhas do arquivo)
                        string[] aux = line.Split(','); // utilizar uma variavel temporaria para separa o conteudo na virgulas, onde estão separados os dados (nome, preco e quantidade)
                        string names = aux[0]; // adicionar o nome na variavel "names", sendo esse o primeiro valor entao sera a variavel temporaria na posicao 0 (primeira)
                        double price = double.Parse(aux[1], CultureInfo.InvariantCulture); // adicionar o preco na variavel "price", sendo esse o segundo valor entao sera a variavel temporaria na posicao 1 (segunda)
                        int quantity = int.Parse(aux[2]); // adicionar a quantidade na variavel "quantity", sendo esse o terceiro valor entao sera a variavel temporaria na posicao 2 (terceira)

                        Product product = new Product(names, price, quantity); // criar e instaciar o contrutor da classe produto (Product) e passar o nome, preco e quantidade antes armazenados nas variaveis

                        sw.WriteLine($"{product.Name}, {product.Total().ToString("F2", CultureInfo.InvariantCulture)}"); // escerever o que foi inserido no objeto product dentro do novo arquivo (summary.csv) 
                    }
                }


            } catch (IOException e) {
                Console.WriteLine($"An error ocurred: {e.Message}");
            }
        }
    }
}
