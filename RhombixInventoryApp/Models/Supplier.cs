namespace RhombixInventoryApp.Models
{
    // The company/person you buy products FROM
    public class Supplier
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string ContactInfo { get; set; } = "";

        public List<Product> Products { get; set; } = new();
    }
}
