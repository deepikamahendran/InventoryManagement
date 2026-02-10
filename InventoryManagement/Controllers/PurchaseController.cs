using InventoryManagement.Data;
using InventoryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System;
using System.Linq;
using Microsoft.VisualBasic;


// tcl,purchase separate
namespace InventoryManagement.Controllers
{

    // Handles full Purchase workflow:
    // Create → Add Items → Save / Cancel → View → Soft Delete
    public class PurchaseController : Controller
    {
        // Database context instance
        private readonly AppDbContext _context;

        // Dependency Injection of AppDbContext
        public PurchaseController(AppDbContext context)
        {
            _context = context;
        }
        // ================= CREATE PAGE =================
        // Loads Create Purchase page
        // Protects page using session validation
        public IActionResult Create()
        {
            // If admin not logged in → redirect to Login
            if (HttpContext.Session.GetString("AdminUser") == null)
                return RedirectToAction("Login", "Account");

            return View();
        }
        // ================= GENERATE GRN =================
        // Generates unique GRN based on date + daily count
        private string GenerateGRN()
        {
            var today = DateTime.Now.ToString("yyyyMMdd");


            // Count purchases created today
            int count = _context.Purchases.Count(p => p.PurchaseDate.Date == DateTime.Today) + 1;
            // Example: GRN-20260206-0001
            return $"GRN-{today}-{count:D4}";
        }

        // ================= CREATE PURCHASE =================
        // Creates purchase header and returns PurchaseId (AJAX)
        [HttpPost]
        public IActionResult CreatePurchase(string vendorName)
        {
            // Validate vendor name
            if (string.IsNullOrWhiteSpace(vendorName))
                return BadRequest();

            // Create purchase header
            var purchase = new Purchase
            {
                GRNNo = GenerateGRN(),
                VendorName = vendorName,
                PurchaseDate = DateTime.Now,
                TotalAmount = 0,
                Status = "Active", // Purchase lifecycle state
                IsDeleted = false
            };

            // Save to database
            _context.Purchases.Add(purchase);
            _context.SaveChanges();

            // Return PurchaseId to frontend
            return Json(new { purchaseId = purchase.PurchaseId });
        }


        // ================= DETAILS PAGE =================
        // Loads purchase details page
        public IActionResult Details(int id)
        {

            // Load active products for dropdown
            ViewBag.Products = _context.Products.Where(p => !p.IsDeleted).ToList();
            return View();
        }

        // ================= PURCHASE HEADER =================
        // Returns GRN, Date, Vendor Name, Status
        [HttpGet]
        public IActionResult GetPurchaseHeader(int purchaseId)
        {
            var p = _context.Purchases.FirstOrDefault(x => x.PurchaseId == purchaseId);
            if (p == null) return NotFound();

            return Json(new
            {
                grn = p.GRNNo,
                date = p.PurchaseDate.ToString("dd-MM-yyyy HH:mm"),
                vendor = p.VendorName,
                status = p.Status
            });
        }

        // ================= GET PRODUCT PRICE =================
        // Fetch product price for selected product
        [HttpGet]
        public IActionResult GetProductPrice(int productId)
        {
            var product = _context.Products.FirstOrDefault(x => x.ProductId == productId);
            return Json(product.ProductPrice);
        }

        // ================= ADD ITEM =================
        // Adds item to purchase or updates quantity if exists
        [HttpPost]
        public IActionResult AddItem(int purchaseId, int productId, int qty)
        {
            // Quantity validation
            if (qty <= 0)
                return BadRequest("Invalid quantity");

            // Fetch active product
            var product = _context.Products
                .FirstOrDefault(x => x.ProductId == productId && !x.IsDeleted);

            if (product == null)
                return NotFound();

            // Fetch purchase header
            var purchase = _context.Purchases
                .FirstOrDefault(p => p.PurchaseId == purchaseId);

            if (purchase == null)
                return NotFound();

            // Check if item already exists
            var existingItem = _context.PurchaseDetails.FirstOrDefault(x =>
                x.PurchaseId == purchaseId &&
                x.ProductId == productId &&
                !x.IsDeleted);

            if (existingItem != null)
            {
                // Increase quantity
                existingItem.Quantity += qty;
                existingItem.TotalAmount = existingItem.Quantity * existingItem.Price;
            }
            else
            {
                // Add new purchase item
                var item = new PurchaseDetail
                {
                    PurchaseId = purchaseId,
                    GRNNo = purchase.GRNNo,  
                    ProductId = productId,
                    ProductName = product.ProductName,
                    Quantity = qty,
                    Price = product.ProductPrice,
                    TotalAmount = qty * product.ProductPrice,
                    IsDeleted = false
                };

                _context.PurchaseDetails.Add(item);
            }

            _context.SaveChanges();
            return Ok();
        }


        // ================= GET ITEMS =================
        // Returns purchase items + total amount
        [HttpGet]
        public IActionResult GetItems(int purchaseId)
        {
            var items = _context.PurchaseDetails
                .Where(x => x.PurchaseId == purchaseId && !x.IsDeleted)
                .Select(x => new
                {
                    x.PurchaseDetailId,
                    x.ProductName,
                    x.Quantity,
                    x.Price,
                    x.GRNNo,
                    total = x.TotalAmount
                }).ToList();

            var totalAmount = items.Sum(x => x.total);

            return Json(new { items, totalAmount });
        }

        // ================= DELETE ITEM =================
        // Soft delete purchase item
        [HttpPost]
        public IActionResult DeleteItem(int id)
        {
            var item = _context.PurchaseDetails.FirstOrDefault(x => x.PurchaseDetailId == id);
            item.IsDeleted = true;
            _context.SaveChanges();
            return Ok();
        }
        // ================= UPDATE ITEM (QTY ONLY) =================
        [HttpPost]
        public IActionResult UpdateQty(int id, int qty)
        {
            if (qty <= 0) return BadRequest("Invalid qty");

            var item = _context.PurchaseDetails
                .FirstOrDefault(x => x.PurchaseDetailId == id && !x.IsDeleted);

            if (item == null) return NotFound();

            item.Quantity = qty;
            item.TotalAmount = qty * item.Price;

            _context.SaveChanges();

            return Ok();
        }

        // ================= SAVE PURCHASE =================
        // Finalizes total amount
        [HttpPost]
        public IActionResult SavePurchase(int purchaseId)
        {
            var purchase = _context.Purchases.FirstOrDefault(p => p.PurchaseId == purchaseId);
            if (purchase == null) return NotFound();

            var items = _context.PurchaseDetails
                .Where(x => x.PurchaseId == purchaseId && !x.IsDeleted)
                .ToList();

            // Prevent saving empty purchase
            if (!items.Any())
                return BadRequest("No items added");

            var total = items.Sum(x => x.TotalAmount);

            purchase.TotalAmount = total;
            _context.SaveChanges();

            return Ok();
        }

        // ================= CANCEL PURCHASE =================
        // Marks purchase as cancelled
        [HttpPost]
        public IActionResult CancelPurchase(int purchaseId)
        {
            var purchase = _context.Purchases.FirstOrDefault(p => p.PurchaseId == purchaseId);
            if (purchase == null) return NotFound();

            purchase.Status = "Cancelled";

            _context.SaveChanges();
            return Ok();
        }


        // ================= PURCHASE LIST PAGE =================
        public IActionResult PurchaseList()
        {
            var purchases = _context.Purchases
                .OrderByDescending(p => p.PurchaseDate)
                .ToList();

            return View(purchases);
        }

        // ================= VIEW PURCHASE DETAILS =================
        public IActionResult ViewDetails(int id)
        {
            var purchase = _context.Purchases.FirstOrDefault(p => p.PurchaseId == id);
            if (purchase == null) return NotFound();

            var items = _context.PurchaseDetails
                .Where(x => x.PurchaseId == id && !x.IsDeleted)
                .ToList();

            ViewBag.Purchase = purchase;
            ViewBag.Items = items;

            return View();
        }

        // ================= GET PURCHASE LIST (AJAX) =================
        [HttpGet]
        public IActionResult GetPurchaseList()
        {
            var list = _context.Purchases
                .Where(p => !p.IsDeleted)   
                .OrderByDescending(p => p.PurchaseDate)
                .Select(p => new
                {
                    p.PurchaseId,
                    p.GRNNo,
                    date = p.PurchaseDate.ToString("dd-MM-yyyy HH:mm"),
                    p.VendorName,
                    p.TotalAmount,
                    p.Status
                })
                .ToList();

            return Json(list);
        }

        // ================= DELETE PURCHASE =================
        // Soft deletes purchase and all related items
        [HttpPost]
        public IActionResult DeletePurchase(int purchaseId)
        {
            var purchase = _context.Purchases.FirstOrDefault(p => p.PurchaseId == purchaseId);
            if (purchase == null) return NotFound();

            purchase.IsDeleted = true;

            var items = _context.PurchaseDetails
                .Where(x => x.PurchaseId == purchaseId)
                .ToList();

            foreach (var item in items)
                item.IsDeleted = true;

            _context.SaveChanges();
            return Ok();
        }

    }
}
