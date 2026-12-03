using LibraryWeb.Data;
using LibraryWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LibraryWeb.Pages.Books
{
    public class EditModel : PageModel
    {
        private readonly BookRepository _repository;

        public EditModel(BookRepository repository)
        {
            _repository = repository;
        }

        [BindProperty]
        public Book Book { get; set; } = new();

        // GET /Books/Edit?id=1: load the existing book into the form
        public IActionResult OnGet(int id)
        {
            var book = _repository.GetById(id);
            if (book == null)
            {
                return NotFound(); // wrong ID in the URL
            }

            Book = book;
            return Page();
        }

        // POST /Books/Edit: validate and save the changes
        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _repository.Update(Book);
            TempData["Message"] = $"Book \"{Book.Title}\" was updated.";
            return RedirectToPage("Index");
        }
    }
}