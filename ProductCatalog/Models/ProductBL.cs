namespace ProductCatalog.Models;

public class ProductBL
{
    public List<Product> listProducts { get; set; } =  new List<Product>();
    
    public ProductBL()
    {
        listProducts.Add(new Product{Id= 101, ProductName= "iPhone", ProductPrice= 550.99, ImageUrl="/images/iphone.png", Description="This product has the following characteristics: Model M4 ram 16gb size 100 Model M4 ram 16gb size 100 " });
        listProducts.Add(new Product {Id= 102, ProductName= "AirPods", ProductPrice= 50.99, ImageUrl="/images/airpod.png", Description="This product has the following characteristics: Model AIRM4 ram 8gb size 100 Model AIRM4 ram 8gb size 100 " });
        listProducts.Add(new Product {Id= 103, ProductName= "iPad", ProductPrice= 850.99, ImageUrl="/images/ipad.png", Description=" This product has the following characteristics: Model M4 mini ram 32gb size 200 Model M4 mini ram 32gb size 200  " });
        listProducts.Add(new Product {Id= 104, ProductName= "Laptop", ProductPrice= 2550.99, ImageUrl="/images/macbookPro.png", Description="This product has the following characteristics: Model M4 PRO ram 64gb size 500 Model Model M4 PRO ram 64gb size 500 Model " });
        listProducts.Add(new Product {Id= 105, ProductName= " Apple Watch", ProductPrice= 70.99, ImageUrl="/images/apple-watch.png", Description="This product has the following characteristics: Model M4 ram 6gb size 20 Model M4 ram 6gb size 20" });
        
    }
    public List<Product> getAllProducts()
    {
        return listProducts;
    }

    public Product getProductById(int id)
    {
        Product product = listProducts.FirstOrDefault(prod => prod.Id == id);
        return product;
    }
}



