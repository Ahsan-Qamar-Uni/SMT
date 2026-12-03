using ProductApi.Models;

namespace ProductApi.Data
{
    public interface IProductRepository
    {
        List<Product> GetAll();              // READ: all products
        List<Product> Search(string term);   // READ: by name or category
        Product? GetById(int id);            // READ: one product, or null
        int Add(Product product);            // CREATE: returns the new ID
        bool Update(Product product);        // UPDATE: false if the ID does not exist
        bool Delete(int id);                 // DELETE: false if the ID does not exist
    }
}