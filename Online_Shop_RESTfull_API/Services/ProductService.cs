using Online_Shop_RESTfull_API.Model;
using Online_Shop_RESTfull_API.Repositories;

namespace Online_Shop_RESTfull_API.Services
{
    public class ProductService
    {
        private ProductRepository _repository;
        public ProductService(ProductRepository productRepository) {
            _repository = productRepository;
        }

        public async Task<List<Product>> GetAllProductsAsync()
        {
            return await _repository.GetAllProductsAsync();
        }

        public async Task AddProductAsync(Product product) {
            await _repository.AddProductAsync(product);
        }
    }
}
