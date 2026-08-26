namespace RhombixInventoryApp.Models
{
    // A record of stock going OUT (you sold to a customer)
    public class Sale
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public Product? Product { get; set; }

        public int Quantity { get; set; }        // how many units sold
        public DateTime SaleDate { get; set; } = DateTime.Now;
    }
}
