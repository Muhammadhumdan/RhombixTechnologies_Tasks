namespace RhombixInventoryApp.Models
{
    // A single item you sell in your "shop"
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }   // current stock — this is what auto-updates
        public int LowStockThreshold { get; set; } = 5; // below this = "low stock" alert

        // Foreign keys — links to Category and Supplier tables
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        public int SupplierId { get; set; }
        public Supplier? Supplier { get; set; }
    }
}
