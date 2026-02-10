using InventoryManagement.Migrations;
using Microsoft.EntityFrameworkCore.Migrations;

namespace InventoryManagement.Models
{
    // Represents PurchaseDetail table (Purchase line items)
    // Stores individual products added to a purchase
    public class PurchaseDetail
    {
        // Primary Key for PurchaseDetail table
        public int PurchaseDetailId { get; set; }

        // Foreign Key → Purchase table
        public int PurchaseId { get; set; }
        // Navigation property (many items belong to one purchase)
        public Purchase Purchase { get; set; }
        // GRN number copied from Purchase header
        // Used for reporting and traceability
        public string GRNNo { get; set; }
        // Foreign Key → Product table
        public int ProductId { get; set; }
        // Product name (stored for historical consistency)
        public string ProductName { get; set; }

        // Quantity of product purchased
        public int Quantity { get; set; }
        // Unit price of product at purchase time
        public decimal Price { get; set; }
        // Total amount = Quantity × Price
        public decimal TotalAmount { get; set; }
        // Soft delete flag
        // true  -> item deleted
        // false -> active item
        public bool IsDeleted { get; set; }
    }
}
