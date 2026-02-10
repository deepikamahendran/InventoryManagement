using InventoryManagement.Data;
using InventoryManagement.Models;
using Microsoft.AspNetCore.Mvc;

// LINQ support (Where, Select, ToList)
using System.Linq;

namespace InventoryManagement.Controllers
{
    // ProductController handles Product CRUD operations
    // Uses AJAX for fetch, add, update, and delete
    public class ProductController : Controller
    {

        // Database context variable
        private readonly AppDbContext _context;
        // Constructor injection of AppDbContext
        public ProductController(AppDbContext context)
        {
            _context = context;
        }
        // =========================
        // PRODUCT PAGE (UI)
        // =========================
        // Loads Product Management page
        // URL: /Product/Index
        public IActionResult Index()
        {
            return View();// Returns Index.cshtml
        }

        // =========================
        // GET ALL PRODUCTS (AJAX)
        // =========================
        // Fetches all non-deleted products
        // Returns JSON data to frontend
        [HttpGet]
        public IActionResult GetProducts()
        {
            var products = _context.Products
                // Ignore soft-deleted products
                .Where(p => !p.IsDeleted)

                // Select only required fields
                .Select(p => new
                {
                    p.ProductId,
                    p.ProductName,
                    p.ProductPrice,
                    p.ProductDescription
                })
                .ToList();
            // Return product list as JSON
            return Json(products);
        }

        // =========================
        // ADD PRODUCT (AJAX)
        // =========================
        [HttpPost]
        public IActionResult AddProduct(Product product)
        {
            // Server-side validation
            if (string.IsNullOrWhiteSpace(product.ProductName) ||
                product.ProductPrice <= 0 ||
                string.IsNullOrWhiteSpace(product.ProductDescription))
            {
                // Return 400 Bad Request if data is invalid
                return BadRequest("Invalid data");
            }

            // Mark product as active (not deleted)
            product.IsDeleted = false;


            // Add product to database
            _context.Products.Add(product);
            _context.SaveChanges();

            // Return success response
            return Ok();
        }

        // =========================
        // UPDATE PRODUCT (AJAX)
        // =========================
        [HttpPost]
        public IActionResult UpdateProduct(Product product)
        {
            // Find existing product by ID
            var existing = _context.Products.Find(product.ProductId);
            if (existing == null) return NotFound(); // Product not found

            // Validate updated data
            if (string.IsNullOrWhiteSpace(product.ProductName) ||
                product.ProductPrice <= 0 ||
                string.IsNullOrWhiteSpace(product.ProductDescription))
            {
                return BadRequest("Invalid data");
            }

            // Update product details
            existing.ProductName = product.ProductName;
            existing.ProductPrice = product.ProductPrice;
            existing.ProductDescription = product.ProductDescription;

            // Save changes to database
            _context.SaveChanges();
            return Ok();
        }
        // =========================
        // SOFT DELETE PRODUCT (AJAX)
        // =========================
        [HttpPost]
        public IActionResult DeleteProduct(int id)
        {
            // Find product by ID
            var product = _context.Products.Find(id);
            if (product == null) return NotFound();

            // Soft delete: mark product as deleted
            product.IsDeleted = true;

            // Save changes
            _context.SaveChanges();
            return Ok();
        }
    }
}
