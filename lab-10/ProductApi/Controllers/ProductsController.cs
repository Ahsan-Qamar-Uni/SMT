using Microsoft.AspNetCore.Mvc;
using ProductApi.Data;
using ProductApi.Models;

namespace ProductApi.Controllers
{
    [ApiController]                 // automatic 400 on invalid models, JSON body binding, ProblemDetails
    [Route("api/[controller]")]     // base URI: /api/products
    public class ProductsController : ControllerBase  // ControllerBase: no views, data only
    {
        private readonly IProductRepository _repository;

        public ProductsController(IProductRepository repository)
        {
            _repository = repository;
        }

        // GET /api/products            -> all products
        // GET /api/products?search=pen -> search by name or category
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult<List<Product>> GetAll([FromQuery] string? search)
        {
            List<Product> products = string.IsNullOrWhiteSpace(search)
                ? _repository.GetAll()
                : _repository.Search(search.Trim());

            return Ok(products); // 200 + JSON array
        }

        // GET /api/products/5
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<Product> GetById(int id)
        {
            var product = _repository.GetById(id);
            if (product == null)
            {
                return NotFound(); // 404
            }
            return Ok(product); // 200 + JSON object
        }

        // POST /api/products   (JSON body)
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<Product> Create(Product product)
        {
            // [ApiController] has already returned 400 if validation failed
            product.Id = _repository.Add(product);

            // 201 Created + Location header /api/products/{id} + the new product
            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
        }

        // PUT /api/products/2   (JSON body with the full product)
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Update(int id, Product product)
        {
            if (id != product.Id)
            {
                return BadRequest("The ID in the URL and the ID in the body must match."); // 400
            }

            bool updated = _repository.Update(product);
            if (!updated)
            {
                return NotFound(); // 404
            }
            return NoContent(); // 204
        }

        // DELETE /api/products/6
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Delete(int id)
        {
            bool deleted = _repository.Delete(id);
            if (!deleted)
            {
                return NotFound(); // 404
            }
            return NoContent(); // 204
        }
    }
}