
using Core.Entities;

namespace Core.Interfaces
{
    public interface IProductRepository
    {
       Task<IReadOnlyList<Product>> GetProductsAsync(string? brand, string? type, string? sort); 
       Task<Product?> GetProductById(int id); //product may not exists so we use "?"
       void AddProduct(Product product);

       Task<IReadOnlyList<string>> GetBrandsAsync();
       Task<IReadOnlyList<string>> GetTypesAsync();



       void UpdateProduct(Product product);

       void DeleteProduct(Product product);

       bool ProductExists(int id);
       Task<bool> SaveChangesAsync();
    }
}