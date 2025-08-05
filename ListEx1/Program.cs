using System.Globalization;

namespace ListEx1 {
    class Programm {
        public static void Main(string[] args) {
            Console.Write("How many employees will be registered? ");
            int choice = int.Parse(Console.ReadLine());

            List<Employe> list = new List<Employe>();
            for(int i = 0; i < choice; i++) {
                Console.WriteLine($"Employee #{i+1}");
                Console.Write($"Id: ");
                int id = int.Parse(Console.ReadLine());
                Console.Write($"Name: ");
                string name = Console.ReadLine();
                Console.Write($"Salary: ");
                double salary = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                list.Add(new Employe(id, name, salary));

            }

            Console.WriteLine("Updated list of employes:");
            foreach (Employe employe in list) {
                Console.WriteLine(employe);
            }

            Console.Write("Enter the employe id that will have salary increase: ");
            int searchId = int.Parse(Console.ReadLine());

            Employe emp = list.Find(x => x.Id == searchId);
            if(emp != null) {
                Console.Write("Enter the percentage: ");
                double percentage = double.Parse(Console.ReadLine());
                emp.increaseSalary(percentage);
            } else {
                Console.WriteLine("That id does not exist!");
            }

            Console.WriteLine("Updated list of employes:");
            foreach(Employe employe in list) {
                Console.WriteLine(employe);
            }

        }
    }
}