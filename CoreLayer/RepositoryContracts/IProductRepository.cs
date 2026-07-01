using CoreLayer.Entities;
using System.Linq.Expressions;

namespace CoreLayer.Repositories;

public interface IProductRepository
{
    Task<IEnumerable<Product>> GetAllAsync();
    Task<IEnumerable<Product>> FindAllAsync(Expression<Func<Product,bool>> condition);
    Task<Product?> FindAsync(Expression<Func<Product,bool>> condition);
    Task<Product> AddAsync(Product product); 
    Task<bool> UpdateAsync(Guid productId, Product product);  
    Task<bool> DeleteAsync(Guid productID);
    Task SaveChangesAsync();
}
