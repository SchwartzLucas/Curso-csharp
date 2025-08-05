using System;

namespace ExMatriz1 {
    class Programm {
        public static void Main(string[] args) {

            Console.Write($"Digite o numero de linhas: ");
            int m = int.Parse(Console.ReadLine());

            Console.Write($"Digite o numero de Colunas: ");
            int n = int.Parse(Console.ReadLine());

            int[,] mat = new int[m, n];

            for (int i = 0; i < m; i++) {

                string[] values = Console.ReadLine().Split(' ');

                for (int j = 0; j < n; j++) {
                    mat[i, j] = int.Parse(values[j]);
                }
            }

            Console.Write("Que numero deseja encontrar? ");
            int number = int.Parse(Console.ReadLine());

            for (int i = 0; i < m; i++) {
                for (int j = 0; j < n; j++) {
                    if (number == mat[i, j]) {
                        Console.WriteLine($"Position: {i},{j}:");
                        if (j > 0) {
                            Console.WriteLine($"Left: {mat[i, j - 1]}");
                        }
                        if (j < n - 1) {

                            Console.WriteLine($"Right {mat[i, j + 1]}");
                        }
                        if (i > 0)
                            Console.WriteLine($"Up {mat[i - 1, j]}");
                        if (i < m - 1)
                            Console.WriteLine($"Down {mat[i + 1, j]}");
                    }
                }

            }
        }
    }
}