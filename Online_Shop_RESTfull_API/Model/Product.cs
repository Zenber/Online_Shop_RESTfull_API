namespace Online_Shop_RESTfull_API.Model
{
    public class Product
    {
        public int ProductId { get; set; }
        public string? name { get; set; } = string.Empty;
        public decimal price { get; set; }
        //Foreign key to Category
        public int CategoryId { get; set; }
        //Navigation property to Category
        public Category Category { get; set; } = null!;
    }
}
