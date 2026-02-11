using System.ComponentModel.DataAnnotations;

namespace ProductCatalog.Models;

public class Category
{
    [Key]
    public int Id { get; set; }

    [Display(Name = "Category Name")]
    public string CategoryName { get; set; }

    public List<Product>? Products { get; set; }

}



