namespace RhombixInventoryApp.Models
{
    // A group that products belong to, e.g. "Electronics", "Groceries"
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";

        // One category can have MANY products (one-to-many relationship)
        public List<Product> Products { get; set; } = new();
    }
}
