using LibraryWeb.Data;
using LibraryWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LibraryWeb.Pages.Books
{
    public class DeleteModel : PageModel
    {
        private readonly IBookRepository _repository;

        public DeleteModel(IBookRepository repository)
        {
            _repository = repository;
        }

        [BindProperty]
        public Book Book { get; set; } = new();

        // GET /Books/Delete?id=2: show the book and ask for confirmation
        public IActionResult OnGet(int id)
        {
            var book = _repository.GetById(id);
            if (book == null)
            {
                return NotFound();
            }

            Book = book;
            return Page();
        }

        // POST /Books/Delete: the Librarian confirmed, so delete through the repository
        public IActionResult OnPost()
        {
            _repository.Delete(Book.Id);
            TempData["Message"] = $"Book #{Book.Id} was deleted.";
            return RedirectToPage("Index");
        }
    }
}