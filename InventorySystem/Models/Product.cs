namespace InventorySystem.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public double Price { get; set; }
        public int Stock { get; set; }
        public int ReorderLevel { get; set; }
        public string Barcode { get; set; }
    }
}
