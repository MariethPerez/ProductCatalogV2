using ProductCatalog.Models;

namespace ProductCatalog.ViewModels
{
    public class CategoryWithListOfProductsViewModel
    {


        public int Id { get; set; }
        public string CategoryName { get; set; }

        public List<Product>? Products { get; set; }
    }
}
