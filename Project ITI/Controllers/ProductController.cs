using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Project_ITI.Context;
using Project_ITI.Models;
using Microsoft.EntityFrameworkCore;


namespace Project_ITI.Controllers
{
    public class ProductController : Controller 
    {
        CompanyContext db = new CompanyContext(); //obj db from db context//to use db

        [HttpGet]
        public IActionResult Index()
        {
            var products = db.Products.Include(p => p.Category);//eager loading 
            return View(products);
        }

        [HttpGet]
        public IActionResult Details(int id) // /Product/Details/id. (controller/action/id)
        {
            var product = db.Products.Include(p => p.Category).FirstOrDefault(p => p.ProductId == id);
            if (product == null)
                return RedirectToAction("Index");

            return View(product);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag._Categories = new SelectList(db.Categories, "CategoryId", "Name");
            return View();
        }

        [HttpPost]
        public IActionResult Create(Product product)
        {//ignor validation category
            ModelState.Remove("Category");

            if (ModelState.IsValid)
            {
                db.Products.Add(product);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ModelState.AddModelError("", "All Fields required");
            ViewBag._Categories = new SelectList(db.Categories, "CategoryId", "Name");
            return View(product);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var product = db.Products.FirstOrDefault(p => p.ProductId == id);
            if (product == null)
                return RedirectToAction("Index");

            ViewBag._Categories = new SelectList(db.Categories, "CategoryId", "Name");
            return View(product);
        }

        [HttpPost]
        public IActionResult Edit(Product product)
        {
            ModelState.Remove("Category");

            if (ModelState.IsValid)
            {
                db.Products.Update(product);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag._Categories = new SelectList(db.Categories, "CategoryId", "Name");
            return View(product);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var product = db.Products.Find(id);
            if (product != null)
            {
                db.Products.Remove(product);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
