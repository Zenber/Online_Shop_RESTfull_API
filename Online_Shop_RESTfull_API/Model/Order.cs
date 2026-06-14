namespace Online_Shop_RESTfull_API.Model
{
    public class Order
    {
        public int OrderId { get; set; }
        //Foreign key to Customer
        public int CustomerId { get; set; }

        public List<Product> Products { get; set; } = new();
    }
}
