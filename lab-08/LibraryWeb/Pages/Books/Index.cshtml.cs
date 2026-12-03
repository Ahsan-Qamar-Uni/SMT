using LibraryWeb.Data;
using LibraryWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LibraryWeb.Pages.Books
{
    public class IndexModel : PageModel
    {
        private readonly IBookRepository _repository; // interface, not a concrete class

        public IndexModel(IBookRepository repository)
        {
            _repository = repository;
        }

        public List<Book> Books { get; set; } = new();

        // SupportsGet = true: filled from the URL query string, e.g. /Books?SearchTerm=martin
        [BindProperty(SupportsGet = true)]
        public string? SearchTerm { get; set; }

        // GET /Books: whole catalog, or search results if a term was entered
        public void OnGet()
        {
            Books = string.IsNullOrWhiteSpace(SearchTerm)
                ? _repository.GetAll()
                : _repository.Search(SearchTerm.Trim());
        }
    }
}