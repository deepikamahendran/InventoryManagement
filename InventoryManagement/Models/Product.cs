using System.ComponentModel.DataAnnotations;

namespace InventoryManagement.Models
{
    // Represents Product master table in database
    // Used in Product CRUD and Purchase module
    public class Product
    {

        // Primary Key for Product table
        [Key]
        public int ProductId { get; set; }

        // Product name (mandatory)
        [Required]
        public string ProductName { get; set; }

        // Product price
        // Decimal used for financial accuracy
        public decimal ProductPrice { get; set; }

        // Description of the product
        public string ProductDescription { get; set; }

        // Soft delete flag
        // true  -> product is deleted (hidden)
        // false -> active product
        public bool IsDeleted { get; set; }
    }
}
