using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductCatalog.Models;
using ProductCatalog.ViewModels;
using System.Collections.Immutable;
using System.Diagnostics;

namespace ProductCatalog.Controllers;

public class ProductController : Controller
{
    AppDbContext _db = new AppDbContext();
    public IActionResult Index()
    {

        List<Product> listProducts = _db.Products.Include(p => p.Category).ToList();
        ViewBag.msg = TempData["msg"];


        return View("Index", listProducts);
    }

    public IActionResult Add()
    {
        ProductWithListOfCategoryViewModel productCategory = new ProductWithListOfCategoryViewModel();

        productCategory.Categories = _db.Categories.ToList();

        return View(productCategory);
    }

    [HttpPost]
    public IActionResult AddSave(ProductWithListOfCategoryViewModel FormProduct)
    {
        if (FormProduct.ProductName == null)
        {
            return View("Add", FormProduct);
        }

        Product newProduct = new Product();

        newProduct.ProductName = FormProduct.ProductName;
        newProduct.ProductPrice = FormProduct.ProductPrice;
        newProduct.ImageUrl = FormProduct.ImageUrl;
        newProduct.Description = FormProduct.Description;
        newProduct.CategoryId = FormProduct.CategoryId;

        _db.Products.Add(newProduct);
        _db.SaveChanges();

        TempData["msg"] = "Added Successfuly";
        return RedirectToAction("Index");
    }

    public IActionResult Edit(int Id)
    {
        Product productToEdit = _db.Products.FirstOrDefault(p => p.Id == Id);
        if (productToEdit == null)
        {
            return NotFound();

        }

        ProductWithListOfCategoryViewModel productCategory = new ProductWithListOfCategoryViewModel();

        productCategory.Id = productToEdit.Id;
        productCategory.ProductName = productToEdit.ProductName;
        productCategory.ProductPrice = productToEdit.ProductPrice;
        productCategory.ImageUrl = productToEdit.ImageUrl;
        productCategory.Description = productToEdit.Description;
        productCategory.CategoryId = productToEdit.CategoryId;
        productCategory.Categories = _db.Categories.ToList();

        return View("Edit", productCategory);
    }

    [HttpPost]
    public IActionResult SaveEdit(ProductWithListOfCategoryViewModel FormProduct)
    {
        if (FormProduct.ProductName == null)
        {
            return View("Index");
        }
        Product DbProduct = _db.Products.FirstOrDefault(e => e.Id == FormProduct.Id);
        DbProduct.ProductName = FormProduct.ProductName;
        DbProduct.ProductPrice = FormProduct.ProductPrice;
        DbProduct.ImageUrl = FormProduct.ImageUrl;
        DbProduct.Description = FormProduct.Description;
        DbProduct.CategoryId = FormProduct.CategoryId;

        _db.SaveChanges();

        TempData["msg"] = "Edited Successfuly";
        return RedirectToAction("Index");
    }

    public IActionResult Delete(int Id)
    {
        Product DbProduct = _db.Products.FirstOrDefault(p => p.Id == Id);
        _db.Products.Remove(DbProduct);
        _db.SaveChanges();
        TempData["msg"] = "Deleted Successfuly";
        return RedirectToAction("Index");
    }


    public IActionResult Details(int Id)
    {
        Product dbProduct = _db.Products.Include(e => e.Category).FirstOrDefault(e => e.Id == Id);
        if (dbProduct == null)
        {
            return NotFound();
        }
        return View("Details", dbProduct);  
    }


    //Methods assigmenr 1

    public ProductBL productBL = new ProductBL();
    public IActionResult AllProducts()
    {
        List<Product> listProducts = productBL.getAllProducts();
        return View("AllProducts", listProducts);
    }

    public IActionResult ProductById(int id)
    {
        Product product = productBL.getProductById(id);
        if (product != null)
        {
            return View("ProductById", product);
        }
        return NotFound();

    }
}
