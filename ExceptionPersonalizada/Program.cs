using ExceptionPersonalizada.Entites;
using ExceptionPersonalizada.Entites.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExceptionPersonalizada {
    internal class Program {
        static void Main(string[] args) {
            try {
                Console.Write("What's the room number? ");
                int number = int.Parse(Console.ReadLine());
                Console.Write("Check-in date (dd/MM/yyyy)");
                DateTime checkin = DateTime.Parse(Console.ReadLine());
                Console.Write("Check-out date (dd/MM/yyyy)");
                DateTime checkout = DateTime.Parse(Console.ReadLine());

                Reservation reservation = new Reservation(number, checkin, checkout);
                Console.WriteLine($"Reservation: {reservation}");

                Console.WriteLine();
                Console.Write("Update the reservation: ");
                Console.Write("Check-in date (dd/MM/yyyy)");
                checkin = DateTime.Parse(Console.ReadLine());
                Console.Write("Check-out date (dd/MM/yyyy)");
                checkout = DateTime.Parse(Console.ReadLine());


                reservation.UpdateDates(checkin, checkout);
                Console.WriteLine($"Reservation: {reservation}");

            } catch (DomainException e) {
                Console.WriteLine($"Error in reservation: {e.Message}");

            } catch (FormatException e) {
                Console.WriteLine($"Error in Format: {e.Message}");

            } catch(Exception e) {
                Console.WriteLine($"Unexpected error: {e.Message}");

            }
        }
    }
}
