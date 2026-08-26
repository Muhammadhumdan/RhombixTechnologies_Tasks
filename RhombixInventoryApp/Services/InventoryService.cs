using Microsoft.EntityFrameworkCore;
using RhombixInventoryApp.Data;
using RhombixInventoryApp.Models;

namespace RhombixInventoryApp.Services
{
    // This class is our "stock clerk" — the only place that changes StockQuantity.
    public class InventoryService
    {
        private readonly AppDbContext _context;

        // EF Core's AppDbContext gets "handed" to this service automatically (dependency injection)
        public InventoryService(AppDbContext context)
        {
            _context = context;
        }

        // Call this when a purchase happens (stock coming IN)
        public async Task<bool> RecordPurchaseAsync(int productId, int quantity)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null) return false; // product doesn't exist

            // 1. Increase stock
            product.StockQuantity += quantity;

            // 2. Save a record of this purchase
            var purchase = new Purchase
            {
                ProductId = productId,
                Quantity = quantity
            };
            _context.Purchases.Add(purchase);

            // 3. Commit both changes to the database together
            await _context.SaveChangesAsync();
            return true;
        }

        // Call this when a sale happens (stock going OUT)
        public async Task<bool> RecordSaleAsync(int productId, int quantity)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null) return false;

            // Guard: don't allow selling more than what's in stock
            if (product.StockQuantity < quantity) return false;

            // 1. Decrease stock
            product.StockQuantity -= quantity;

            // 2. Save a record of this sale
            var sale = new Sale
            {
                ProductId = productId,
                Quantity = quantity
            };
            _context.Sales.Add(sale);

            // 3. Commit both changes together
            await _context.SaveChangesAsync();
            return true;
        }

        // Helper: get all products currently below their low-stock threshold
        public async Task<List<Product>> GetLowStockProductsAsync()
        {
            return await _context.Products
                .Where(p => p.StockQuantity <= p.LowStockThreshold)
                .ToListAsync();
        }
    }
}
