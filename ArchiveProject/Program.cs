using System;
using System.Globalization;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualBasic.FileIO;
using ArchiveProject.Entities;

namespace ArchiveProject {
    internal class Program {
        static double ConvertForDoubleOnly(string value) {
            if (string.IsNullOrWhiteSpace(value)) return 0;

            string limpo = value.Replace("R$", "")
                                .Replace(" ", "")
                                .Replace(".", "")
                                .Replace(",", ".")
                                .Trim();

            return double.Parse(limpo, CultureInfo.InvariantCulture);
        }

        static void Main(string[] args) {
            string caminhoArquivo = @"C:\Users\Lucas\Downloads\Nossa casa.csv";
            string caminhoSaida = @"C:\Users\Lucas\Downloads\saida_ordenada.csv";

            List<Information> informacoes = new List<Information>();

            try {
                using (TextFieldParser parser = new TextFieldParser(caminhoArquivo)) {
                    parser.TextFieldType = FieldType.Delimited;
                    parser.SetDelimiters(",");
                    parser.HasFieldsEnclosedInQuotes = true;

                    while (!parser.EndOfData) {
                        string[] fields = parser.ReadFields();

                        for (int i = 0; i + 3 < fields.Length; i++) {
                            string dataStr = fields[i]?.Trim();
                            string valorStr = fields[i + 1]?.Trim();
                            string onde = fields[i + 2]?.Trim();
                            string oque = fields[i + 3]?.Trim();

                            if (DateTime.TryParse(dataStr, out DateTime data) && !string.IsNullOrWhiteSpace(valorStr)) {
                                try {
                                    double valor = ConvertForDoubleOnly(valorStr);
                                    informacoes.Add(new Information(data, valor, onde, oque));
                                    i += 3; 
                                } catch (Exception ex) {
                                    Console.WriteLine($"Erro ao converter valor '{valorStr}': {ex.Message}");
                                }
                            }
                        }
                    }
                }

                informacoes.Sort();

                using (StreamWriter writer = new StreamWriter(caminhoSaida, false)) {

                    writer.WriteLine("Data,Valor,Onde,O que"); 
                    double sum = 0;
                    foreach (var info in informacoes) {
                        string linha = $"\"{info.Date:dd/MM/yyyy}\",\"R$ {info.Spends.ToString("N2", new CultureInfo("pt-BR"))}\",\"{info.Where}\",\"{info.What}\"";
                        writer.WriteLine(linha);
                        sum += info.Spends;
                    }
                    writer.WriteLine($"Total de dinheiro: {sum}");

                }

                Console.WriteLine("Arquivo exportado com sucesso!");
                Console.WriteLine("Local: " + caminhoSaida);
            } catch (IOException e) {
                Console.WriteLine($"UM erro no arquivo ocorreu: {e.Message}");
            } catch (FormatException e) {
                Console.WriteLine($"Erro de formato: {e.Message}");

            } catch (Exception e) {
                Console.WriteLine($"Erro geral: {e.Message}");
            }
        }
    }
}