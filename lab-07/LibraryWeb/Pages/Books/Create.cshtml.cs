using LibraryWeb.Data;
using LibraryWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LibraryWeb.Pages.Books
{
    public class CreateModel : PageModel
    {
        private readonly BookRepository _repository;

        public CreateModel(BookRepository repository)
        {
            _repository = repository;
        }

        [BindProperty] // filled automatically from the submitted form
        public Book Book { get; set; } = new();

        // GET /Books/Create: show the empty form
        public void OnGet()
        {
        }

        // POST /Books/Create: validate and save
        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page(); // show the form again with error messages
            }

            _repository.Add(Book);
            TempData["Message"] = $"Book \"{Book.Title}\" was added.";
            return RedirectToPage("Index"); // Post/Redirect/Get
        }
    }
}