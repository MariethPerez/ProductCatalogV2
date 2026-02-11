using ProductCatalog.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductCatalog.ViewModels
{
    public class ProductWithListOfCategoryViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Product Name")]
        public string ProductName { get; set; }


        [Display(Name = "Product Price")]
        public double? ProductPrice { get; set; }

        [Display(Name = "Image Url")]
        public string? ImageUrl { get; set; }

        [Display(Name = "Description")]
        public string? Description { get; set; }

        [Display(Name = "Category Id")]
        public int CategoryId { get; set; }
        //public Category Category { get; set; }
        public List<Category> Categories { get; set; } = new();
    }
}



