using LibraryWeb.Data;
using LibraryWeb.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LibraryWeb.Pages.Books
{
    public class IndexModel : PageModel
    {
        private readonly BookRepository _repository;

        // The repository is injected automatically (registered in Program.cs)
        public IndexModel(BookRepository repository)
        {
            _repository = repository;
        }

        public List<Book> Books { get; set; } = new();

        // GET /Books: load the full catalog
        public void OnGet()
        {
            Books = _repository.GetAll();
        }
    }
}