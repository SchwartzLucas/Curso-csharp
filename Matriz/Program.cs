using System;

namespace Matriz {
    class Programm {
        public static void Main(string[] args) {
            int n = int.Parse(Console.ReadLine());


            int[,] mat = new int[n, n];

            for (int i = 0; i < n; i++) {

                string[] values = Console.ReadLine().Split(' ');

                for (int j = 0; j < n; j++) {
                    mat[i, j] = int.Parse((string)values[j]);
                }
            }

            int[] mainDiagonal = new int[n];
            int negativeNumbers = 0;

            for (int i = 0; i < n; i++) {
                for (int j = 0; j < n; j++) {
                    if (i == j) {
                        mainDiagonal[i] = mat[i, j];
                    }
                    if (mat[i, j] < 0) {
                        negativeNumbers++;
                    }

                }
            }

            Console.WriteLine($"Main Diagonal:");
            for (int i = 0; i < n; i++) {
                Console.Write($"{mainDiagonal[i]} ");
            }
            Console.WriteLine($"\nNegative Numbers: {negativeNumbers}");

            for (int i = 0; i < n; i++) {
                for (int j = 0; j < n; j++) {
                    Console.Write($"{mat[i, j]}\t");
                }
                Console.WriteLine();
            }
        }
    }
}