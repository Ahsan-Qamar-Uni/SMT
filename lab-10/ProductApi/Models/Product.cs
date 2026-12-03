using System.ComponentModel.DataAnnotations;

namespace ProductApi.Models
{
    // The resource: serialized to and from JSON by the API
    public class Product
    {
        public const int LowStockLimit = 5;

        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category is required.")]
        [StringLength(50)]
        public string Category { get; set; } = string.Empty;

        [Range(typeof(decimal), "1", "1000000", ErrorMessage = "Price must be between 1 and 1,000,000.")]
        public decimal Price { get; set; }

        [Range(0, 10000, ErrorMessage = "Quantity must be between 0 and 10,000.")]
        public int Quantity { get; set; }

        // Read-only: included in JSON responses, ignored in JSON requests
        public decimal StockValue => Price * Quantity;

        public bool IsLowStock => Quantity < LowStockLimit;
    }
}