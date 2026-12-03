using LibraryWeb.Models;
using Microsoft.Data.SqlClient;

namespace LibraryWeb.Data
{
    // BookRepository holds ALL the SQL of the application in one class
    public class BookRepository
    {
        private readonly string _connectionString;

        // The connection string is read from appsettings.json
        public BookRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("LibraryDB")
                ?? throw new InvalidOperationException("Connection string 'LibraryDB' not found.");
        }

        // READ: all books, sorted by title
        public List<Book> GetAll()
        {
            var books = new List<Book>();
            const string sql = "SELECT Id, Isbn, Title, Author, Status FROM Books ORDER BY Title";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();
            while (reader.Read()) // one loop per row
            {
                books.Add(MapBook(reader));
            }
            return books;
        }

        // READ: one book by its ID, or null if it does not exist
        public Book? GetById(int id)
        {
            const string sql = "SELECT Id, Isbn, Title, Author, Status FROM Books WHERE Id = @Id";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", id); // parameter, not string joining
            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();
            return reader.Read() ? MapBook(reader) : null;
        }

        // CREATE: insert a new book
        public void Add(Book book)
        {
            const string sql = "INSERT INTO Books (Isbn, Title, Author, Status) " +
                               "VALUES (@Isbn, @Title, @Author, @Status)";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Isbn", book.Isbn);
            command.Parameters.AddWithValue("@Title", book.Title);
            command.Parameters.AddWithValue("@Author", book.Author);
            command.Parameters.AddWithValue("@Status", book.Status);
            connection.Open();
            command.ExecuteNonQuery(); // returns rows affected (1)
        }

        // UPDATE: change an existing book
        public void Update(Book book)
        {
            const string sql = "UPDATE Books SET Isbn = @Isbn, Title = @Title, " +
                               "Author = @Author, Status = @Status WHERE Id = @Id";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Isbn", book.Isbn);
            command.Parameters.AddWithValue("@Title", book.Title);
            command.Parameters.AddWithValue("@Author", book.Author);
            command.Parameters.AddWithValue("@Status", book.Status);
            command.Parameters.AddWithValue("@Id", book.Id);
            connection.Open();
            command.ExecuteNonQuery();
        }

        // DELETE: remove a book by its ID
        public void Delete(int id)
        {
            const string sql = "DELETE FROM Books WHERE Id = @Id";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", id);
            connection.Open();
            command.ExecuteNonQuery();
        }

        // Converts the current reader row into a Book object
        private static Book MapBook(SqlDataReader reader)
        {
            return new Book
            {
                Id = reader.GetInt32(0),
                Isbn = reader.GetString(1),
                Title = reader.GetString(2),
                Author = reader.GetString(3),
                Status = reader.GetString(4)
            };
        }
    }
}