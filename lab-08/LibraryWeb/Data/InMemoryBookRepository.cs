using LibraryWeb.Models;

namespace LibraryWeb.Data
{
    // Concrete repository 2: stores books in a List<Book> (Lab 06 generic collection)
    // Useful for testing and demos without a database; data is lost on restart
    public class InMemoryBookRepository : IBookRepository
    {
        // Same three sample books as Labs 04 to 07
        private readonly List<Book> _books = new()
        {
            new Book { Id = 1, Isbn = "978-0134685991", Title = "Clean Code", Author = "Robert C. Martin", Status = "Available" },
            new Book { Id = 2, Isbn = "978-0596007126", Title = "Head First Design Patterns", Author = "Eric Freeman", Status = "Available" },
            new Book { Id = 3, Isbn = "978-0132350884", Title = "The Pragmatic Programmer", Author = "David Thomas", Status = "Available" }
        };

        private int _nextId = 4; // works like the IDENTITY column in SQL Server

        // READ: all books, sorted by title
        public List<Book> GetAll()
        {
            return _books.OrderBy(b => b.Title).ToList();
        }

        // READ: case-insensitive search in title, author, or ISBN (FR-02)
        public List<Book> Search(string term)
        {
            return _books
                .Where(b => b.Title.Contains(term, StringComparison.OrdinalIgnoreCase)
                         || b.Author.Contains(term, StringComparison.OrdinalIgnoreCase)
                         || b.Isbn.Contains(term, StringComparison.OrdinalIgnoreCase))
                .OrderBy(b => b.Title)
                .ToList();
        }

        // READ: one book by its ID, or null
        public Book? GetById(int id)
        {
            return _books.FirstOrDefault(b => b.Id == id);
        }

        // CREATE: give the book the next ID and add it to the list
        public void Add(Book book)
        {
            book.Id = _nextId++;
            _books.Add(book);
        }

        // UPDATE: copy the new values into the stored book
        public void Update(Book book)
        {
            Book? existing = GetById(book.Id);
            if (existing == null)
            {
                return; // nothing to update
            }

            existing.Isbn = book.Isbn;
            existing.Title = book.Title;
            existing.Author = book.Author;
            existing.Status = book.Status;
        }

        // DELETE: remove the book from the list
        public void Delete(int id)
        {
            Book? existing = GetById(id);
            if (existing != null)
            {
                _books.Remove(existing);
            }
        }
    }
}