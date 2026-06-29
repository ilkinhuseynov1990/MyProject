using MyProject.Data;
using MyProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyProject.Helpers
{
    public class WorkingWithProducts
    {
        private List<Product>? products;

        public List<Product> GetProducs()
        {
            products = ProductList.GetProducts();
            return products;
        }

        public Product? GetProduct(int Id)
        {
            products = GetProducs();
            var product = products!.FirstOrDefault(s => s.Id == Id);

            if (product is not null)
                return product;

            return null;
        }
    }
}
