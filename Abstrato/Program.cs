using System.Globalization;
using Abstrato.Entities;
using Abstrato.Entities.Enums;

namespace Abstrato {
    class Program {
        static void Main(string[] args) {

            Console.Write("Enter the number os shpaes: ");
            int n = int.Parse(Console.ReadLine());

            List<Shape> shape = new List<Shape>();

            for (int i = 1; i <= n; i++) {
                Console.WriteLine($"Shape #{i} data:");
                Console.Write("Rectangle or circle (r/c)? ");
                char ch = char.Parse(Console.ReadLine());
                Console.Write("Color (Black/Blue/Red)? ");
                Color color = Enum.Parse<Color>(Console.ReadLine());

                if (ch == 'r') {
                    Console.Write("Width: ");
                    double width = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                    Console.Write("Height: ");
                    double height = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

                    shape.Add(new Rectangle(color, width, height));

                } else if (ch == 'c'){
                    Console.Write("Radius:");
                    double radius = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

                    shape.Add(new Circle(radius, color));
                }
            }
            Console.WriteLine();
            Console.WriteLine("SHAPE AREAS:");
            foreach (Shape shapes in shape) {
                Console.WriteLine(shapes.Area().ToString("F2", CultureInfo.InvariantCulture));
            }

        }
    }
}
