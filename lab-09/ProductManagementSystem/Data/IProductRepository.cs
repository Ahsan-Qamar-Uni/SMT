using ProductManagementSystem.Models;

namespace ProductManagementSystem.Data
{
    // Repository contract (same pattern as Lab 08)
    public interface IProductRepository
    {
        List<Product> GetAll();              // READ: all products
        List<Product> Search(string term);   // READ: by name or category
        Product? GetById(int id);            // READ: one product, or null
        void Add(Product product);           // CREATE
        void Update(Product product);        // UPDATE
        void Delete(int id);                 // DELETE
    }
}