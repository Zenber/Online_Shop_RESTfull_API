namespace Online_Shop_RESTfull_API.Model
{
    public class Category
    {
        public int CategoryId { get; set; }
        public string? Name { get; set; } = string.Empty;
        //Navigation property to Products
        public List<Product> Products { get; set; } = new();
    }
}
