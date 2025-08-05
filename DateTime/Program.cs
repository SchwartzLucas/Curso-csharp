using System.Globalization;

namespace Datetime {
    class Program {
        static void Main(string[] args) {

            // DateTime(anos,mes,dia) -- DateTime(anos,mes,dia,horas,minutos,segundos,milissecundos)
            //contrutores
            DateTime d1 = new DateTime(2025,05,25,05,25,42);

           

            // builders
            DateTime d2 = DateTime.Now;
            DateTime d3 = DateTime.Today; // data hoje e horario zerado
            DateTime d4 = DateTime.UtcNow; // horario de agora no fuso de GMT +3


            DateTime date = DateTime.Parse("2000-04-15 23:13:22"); // ano mes dia e horario(data de banco de dados)
            DateTime date2 = DateTime.ParseExact("2000-08-15", "yyyy-MM-dd", CultureInfo.InvariantCulture);
            DateTime date3 = DateTime.ParseExact("23/05/2025 11:15:40", "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);

            Console.WriteLine(date3);
         
        }
    }
}