using DemoEcommerce.Library.Models;
using DemoEcommerce.Library.Models.Responses;
using EcommersDemo.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace EcommersDemo.Api.Services
{
    public class ProductService : IProductServices
    {
        private readonly AppDbContext appDbContext;

        public ProductService(AppDbContext appDbContext)
        {
            this.appDbContext = appDbContext;
        }
        public async Task<ServiceResponse> AddProductAsync(Product product)
        {
            {
                if (product == null)
                    return new ServiceResponse() { Message = "Bad Request", Success = false };
                var chk = await appDbContext.Products.Where(p => p.Name.ToLower().Equals(product.Name.ToLower())).FirstOrDefaultAsync();
                if (chk == null)
                {
                    appDbContext.Products.Add(product);
                    await appDbContext.SaveChangesAsync();
                    return new ServiceResponse() { Message = "Product  Added", Success = true };

                }

                return new ServiceResponse() { Message = "Product already Added", Success = false };
            }
        }

        public async Task<ServiceResponse> DeleteProductAsync(int Id)
        {
            var product = await appDbContext.Products.FirstOrDefaultAsync(p => p.Id == Id);
            if (product is null)
                return new ServiceResponse() { Message = "Product not found ", Success = true };
            appDbContext.Products.Remove(product);
            await appDbContext.SaveChangesAsync();
            return new ServiceResponse() { Message = "Product deleted", Success = true };
            
        }

        public Task<Product> GetProductByIdAsync(int Id)
        {
            throw new NotImplementedException();
        }

        public Task<List<Product>> GetProductsAsync()
        {
            throw new NotImplementedException();
        }

        public Task<ServiceResponse> UpdateProductAsync(Product product)
        {
            throw new NotImplementedException();
        }
    }
}
