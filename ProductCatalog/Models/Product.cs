using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ProductCatalog.Models;
public class Product
{
    [Key]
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

    [ForeignKey("Category")]

    public int CategoryId { get; set; }
    public Category Category { get; set; }

}



