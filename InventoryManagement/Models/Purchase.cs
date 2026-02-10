using InventoryManagement.Models;
using System.ComponentModel.DataAnnotations;

namespace InventoryManagement.Models
{
    // Represents Purchase Header table in database
    // Stores overall purchase information (GRN, vendor, total, status)
    public class Purchase
    {
        // Primary Key for Purchase table
        [Key]
        public int PurchaseId { get; set; }

        // Goods Receipt Number (Unique for each purchase)
        public string GRNNo { get; set; }

        // Date and time when purchase was created
        public DateTime PurchaseDate { get; set; }

        // Vendor / Supplier name
        public string VendorName { get; set; }

        // Final calculated total amount of the purchase
        public decimal TotalAmount { get; set; }

        // Purchase status (Active / Cancelled)
        public string Status { get; set; }

        // Soft delete flag
        // true  -> purchase deleted
        // false -> active purchase
        public bool IsDeleted { get; set; }

        // Navigation property
        // One Purchase can have multiple PurchaseDetails (items)
        public ICollection<PurchaseDetail> PurchaseDetails { get; set; }
    }
}
