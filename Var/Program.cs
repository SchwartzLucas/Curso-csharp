using System;

namespace Course {
    class StringMethods {
        static void Main(string[] args) {

            string original = "abcde FGHIJ abc DEFG";

            string s1 = original.ToUpper();
            string s2 = original.ToLower();
            string s3 = original.Trim(); // apagar os espacos em brancos

            int n1 = original.IndexOf("fg");
            int n2 = original.LastIndexOf("fg");
            
            string s4 = original.Substring(3, 5); // Remove tudo apartir do index 3 ate 5 casas

            string s5 = original.Replace('a', 'x'); // troca todo A por X

            bool b1 = String.IsNullOrEmpty(original); // Testar se o conteudo 'e nulo ou vazia
            bool b2 = String.IsNullOrWhiteSpace(original); // testar se o conteudo e nulo e espaco em braco



            Console.WriteLine($"Original: {original}\nToUpper: {s1}");
            Console.WriteLine($"Original: {original}\nToLower: {s2}");
            Console.WriteLine($"Original: {original}\nTrim: {s3}");

            Console.WriteLine($"Original: {original}\nSubstrinh: {s4}");
            Console.WriteLine($"Original: {original}\nReplace de A por X: {s5}");
        }
    }
}