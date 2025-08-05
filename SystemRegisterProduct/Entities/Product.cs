using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


/*

Etapas Passo a Passo

Etapa 1: Planejamento rápido
	•	Classe principal: Produto
	•	Id (int)
	•	Nome (string)
	•	Preço (decimal)
	•	Estoque (int)
	•	Lista de produtos: será uma List<Produto> armazenada em memória.
 */
namespace SystemRegisterProduct.Entities {
    class Product {

        public int Id { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }
        public Product() { }

        public Product(int id, string name, double price, int stock) {
            Id = id;
            Name = name;
            Price = price;
        }

        /*
         Funcionalidades:
	•	Cadastrar produto
	•	Listar produtos
	•	Buscar produto por nome
	•	Atualizar produto
	•	Remover produto
         */

       

    }

}

