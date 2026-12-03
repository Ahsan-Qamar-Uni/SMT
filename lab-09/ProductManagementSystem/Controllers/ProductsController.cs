using Microsoft.AspNetCore.Mvc;
using ProductManagementSystem.Data;
using ProductManagementSystem.Models;

namespace ProductManagementSystem.Controllers
{
    // CONTROLLER: receives requests, uses the repository, chooses the view
    public class ProductsController : Controller
    {
        private readonly IProductRepository _repository;

        // The repository is injected by ASP.NET Core (registered in Program.cs)
        public ProductsController(IProductRepository repository)
        {
            _repository = repository;
        }

        // GET /Products  or  /Products?searchTerm=pen
        public IActionResult Index(string? searchTerm)
        {
            List<Product> products = string.IsNullOrWhiteSpace(searchTerm)
                ? _repository.GetAll()
                : _repository.Search(searchTerm.Trim());

            ViewData["SearchTerm"] = searchTerm; // keeps the text in the search box
            return View(products);
        }

        // GET /Products/Details/5
        public IActionResult Details(int id)
        {
            var product = _repository.GetById(id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        // GET /Products/Create: show the empty form
        [HttpGet]
        public IActionResult Create()
        {
            return View(new Product());
        }

        // POST /Products/Create: validate and save
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Product product)
        {
            if (!ModelState.IsValid)
            {
                return View(product); // show the form again with error messages
            }

            _repository.Add(product);
            TempData["Message"] = $"Product \"{product.Name}\" was added.";
            return RedirectToAction(nameof(Index)); // Post/Redirect/Get
        }

        // GET /Products/Edit/2: load the product into the form
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var product = _repository.GetById(id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        // POST /Products/Edit/2: validate and save the changes
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Product product)
        {
            if (id != product.Id)
            {
                return BadRequest(); // URL ID and form ID must match
            }

            if (!ModelState.IsValid)
            {
                return View(product);
            }

            _repository.Update(product);
            TempData["Message"] = $"Product \"{product.Name}\" was updated.";
            return RedirectToAction(nameof(Index));
        }

        // GET /Products/Delete/4: show the confirmation page
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var product = _repository.GetById(id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        // POST /Products/Delete/4: the user confirmed, so delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _repository.Delete(id);
            TempData["Message"] = $"Product #{id} was deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}   