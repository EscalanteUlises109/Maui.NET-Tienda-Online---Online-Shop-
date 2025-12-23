using DemoEcommerce.Library.Models;
using DemoEcommerce.Library.Models.Responses;

namespace EcommersDemo.Api.Services
{
    public interface IProductServices
    {
        Task<ServiceResponse> AddProductAsync(Product product);
        Task<ServiceResponse> UpdateProductAsync(Product product);
        Task<ServiceResponse> DeleteProductAsync(int Id);
        Task<Product> GetProductByIdAsync(int Id);
        Task<List<Product>> GetProductsAsync();

    }
}
