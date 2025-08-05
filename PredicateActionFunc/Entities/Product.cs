using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PredicateActionFunc.Entities {
    internal class Product {

        public double Price { get; set; }
        public string Name { get; set; }

        public Product(string name, double price) {
            Name = name;
            Price = price;
        }

        public override string ToString() {
            return $"Name: {Name}, {Price}";
        }
    }
}
