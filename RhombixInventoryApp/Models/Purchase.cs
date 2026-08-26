namespace RhombixInventoryApp.Models
{
    // A record of stock coming IN (you bought from a supplier)
    public class Purchase
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public Product? Product { get; set; }

        public int Quantity { get; set; }        // how many units purchased
        public DateTime PurchaseDate { get; set; } = DateTime.Now;

    }
}
