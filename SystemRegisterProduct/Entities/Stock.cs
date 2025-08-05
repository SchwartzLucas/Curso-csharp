using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace SystemRegisterProduct.Entities {
    class Stock {

        public int Quantity { get; set; }
        public List<Product> Product { get; set; } = new List<Product>();

        public Stock() { }
        public Stock(int quantity) {
            Quantity = quantity;
        }
        public void ListProducts() {

        }

        public void FindProduct(string name) {
            if (name != null) {
                Product.Contains(name);
            }
        }

        public void UpdateProduct(Product product, int id, string name, double price, int stock) {
            product.Id = id;
            product.Name = name;
            product.Price = price;
        }

        public void AddProduct(Product product) {
            Product.Add(product);
        }

        public void DeleteProduct(Product product) {
            Product.Remove(product);
        }
    }
}
