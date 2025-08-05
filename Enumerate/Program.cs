using Enumerate.Entities;
using Enumerate.Entities.Enums;
using System;

namespace Enumerate {
    class Program {
        static void Main(string[] args) {

            Order order = new Order { Id = 1000, Moment = DateTime.Now, Status = OrderStatus.Pendingpayment};

            Console.WriteLine(order);

            string txt = OrderStatus.Pendingpayment.ToString(); // enumerate to string

            Console.WriteLine(txt);

            OrderStatus os = Enum.Parse<OrderStatus>("Delivered"); // string to enumerate

            Console.WriteLine(os);

        }
    }
}