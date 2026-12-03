using LibraryWeb.Data;
using LibraryWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LibraryWeb.Pages.Books
{
    public class CreateModel : PageModel
    {
        private readonly IBookRepository _repository;

        public CreateModel(IBookRepository repository)
        {
            _repository = repository;
        }

        [BindProperty]
        public Book Book { get; set; } = new();

        // GET /Books/Create: show the empty form
        public void OnGet()
        {
        }

        // POST /Books/Create: validate and save through the repository
        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _repository.Add(Book);
            TempData["Message"] = $"Book \"{Book.Title}\" was added.";
            return RedirectToPage("Index");
        }
    }
}