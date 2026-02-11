using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductCatalog.Models;
using ProductCatalog.ViewModels;
using System.Collections.Immutable;
using System.Diagnostics;

namespace ProductCatalog.Controllers;

public class CategoryController : Controller
{
    AppDbContext _db = new AppDbContext();

    public IActionResult Index()
    {

        List<Category> listCategories = _db.Categories.ToList();
        ViewBag.msg = TempData["msg"];
        return View("Index", listCategories);
    }

    public IActionResult Add()
    {

        return View();
    }

    [HttpPost]
    public IActionResult AddSave(Category FormCategory)
    {
        if (FormCategory.CategoryName == null)
        {
            return View("Add", FormCategory);
        }

        Category newCategory = new Category();

        newCategory.CategoryName = FormCategory.CategoryName;


        _db.Categories.Add(newCategory);
        _db.SaveChanges();

        TempData["msg"] = "Added Successfuly";
        return RedirectToAction("Index");
    }

    public IActionResult Edit(int Id)
    {
        Category categoryToEdit = _db.Categories.FirstOrDefault(c => c.Id == Id);
        if (categoryToEdit == null)
        {
            return NotFound();

        }
        return View("Edit", categoryToEdit);

    }

    [HttpPost]
    public IActionResult SaveEdit(Category FormCategory)
    {
        if (FormCategory.CategoryName == null)
        {
            return View("Index");
        }
        Category DbCategory = _db.Categories.FirstOrDefault(c => c.Id == FormCategory.Id);
        DbCategory.CategoryName = FormCategory.CategoryName;

        _db.SaveChanges();

        TempData["msg"] = "Edited Successfuly";
        return RedirectToAction("Index");

    }

    public IActionResult Delete(int Id)
    {
        
        Category DbCategory = _db.Categories.FirstOrDefault(c => c.Id == Id);
        _db.Categories.Remove(DbCategory);
        _db.SaveChanges();
        TempData["msg"] = "Deleted Successfuly";
        return RedirectToAction("Index");
    }


    public IActionResult Details(int Id)
    {
        Category dbCategory = _db.Categories.Include(c => c.Products).FirstOrDefault(c => c.Id == Id);
        if (dbCategory == null)
        {
            return NotFound();
        }
        return View("Details", dbCategory);  
    }



}
