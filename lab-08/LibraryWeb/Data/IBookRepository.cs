using LibraryWeb.Models;

namespace LibraryWeb.Data
{
    // The contract: WHAT the application can do with books,
    // without saying WHERE or HOW the books are stored
    public interface IBookRepository
    {
        List<Book> GetAll();             // READ: whole catalog
        List<Book> Search(string term);  // READ: FR-02 search by title, author, or ISBN
        Book? GetById(int id);           // READ: one book, or null
        void Add(Book book);             // CREATE
        void Update(Book book);          // UPDATE
        void Delete(int id);             // DELETE
    }
}