using MyProject.Models;

namespace MyProject.Data
{
    public class ProductList
    {
        private static List<Product> Products = new List<Product>()
        {
            new Product{Id = 1, ProductName = "Rtx 500", ProductDescription ="VideoCart High Resolution"},
            new Product{Id = 2, ProductName = "Nvideo 9090", ProductDescription ="Simple videocart for Laptop"},
            new Product{Id = 3, ProductName = "Processon i5", ProductDescription ="10 evolotion"},
            new Product{Id = 4, ProductName = "Processor i7" , ProductDescription ="Most famous processor."},
        };


        public static List<Product> GetProducts() => Products;
    }
}
