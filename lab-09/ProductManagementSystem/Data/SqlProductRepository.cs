using Microsoft.Data.SqlClient;
using ProductManagementSystem.Models;

namespace ProductManagementSystem.Data
{
    // Concrete repository: all SQL of the application lives here (ADO.NET)
    public class SqlProductRepository : IProductRepository
    {
        private readonly string _connectionString;

        public SqlProductRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ProductDB")
                ?? throw new InvalidOperationException("Connection string 'ProductDB' not found.");
        }

        // READ: all products sorted by name
        public List<Product> GetAll()
        {
            const string sql = "SELECT Id, Name, Category, Price, Quantity FROM Products ORDER BY Name";
            return ReadList(sql, null);
        }

        // READ: products whose name or category contains the term
        public List<Product> Search(string term)
        {
            const string sql = "SELECT Id, Name, Category, Price, Quantity FROM Products " +
                               "WHERE Name LIKE @Term OR Category LIKE @Term ORDER BY Name";
            return ReadList(sql, "%" + term + "%");
        }

        // READ: one product by ID, or null
        public Product? GetById(int id)
        {
            const string sql = "SELECT Id, Name, Category, Price, Quantity FROM Products WHERE Id = @Id";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", id);
            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();
            return reader.Read() ? MapProduct(reader) : null;
        }

        // CREATE
        public void Add(Product product)
        {
            const string sql = "INSERT INTO Products (Name, Category, Price, Quantity) " +
                               "VALUES (@Name, @Category, @Price, @Quantity)";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Name", product.Name);
            command.Parameters.AddWithValue("@Category", product.Category);
            command.Parameters.AddWithValue("@Price", product.Price);
            command.Parameters.AddWithValue("@Quantity", product.Quantity);
            connection.Open();
            command.ExecuteNonQuery();
        }

        // UPDATE
        public void Update(Product product)
        {
            const string sql = "UPDATE Products SET Name = @Name, Category = @Category, " +
                               "Price = @Price, Quantity = @Quantity WHERE Id = @Id";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Name", product.Name);
            command.Parameters.AddWithValue("@Category", product.Category);
            command.Parameters.AddWithValue("@Price", product.Price);
            command.Parameters.AddWithValue("@Quantity", product.Quantity);
            command.Parameters.AddWithValue("@Id", product.Id);
            connection.Open();
            command.ExecuteNonQuery();
        }

        // DELETE
        public void Delete(int id)
        {
            const string sql = "DELETE FROM Products WHERE Id = @Id";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", id);
            connection.Open();
            command.ExecuteNonQuery();
        }

        // Shared helper: runs a SELECT (with an optional @Term parameter) and returns the list
        private List<Product> ReadList(string sql, string? term)
        {
            var products = new List<Product>();

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            if (term != null)
            {
                command.Parameters.AddWithValue("@Term", term);
            }
            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                products.Add(MapProduct(reader));
            }
            return products;
        }

        // Converts the current reader row into a Product object
        private static Product MapProduct(SqlDataReader reader)
        {
            return new Product
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Category = reader.GetString(2),
                Price = reader.GetDecimal(3),
                Quantity = reader.GetInt32(4)
            };
        }
    }
}