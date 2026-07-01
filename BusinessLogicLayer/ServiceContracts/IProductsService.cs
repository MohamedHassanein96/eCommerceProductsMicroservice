using BusinessLogicLayer.DTO;
using CoreLayer.Entities;
using System.Linq.Expressions;

namespace BusinessLogicLayer.ServiceContracts;

public interface IProductsService
{
    Task<List<ProductResponse>> GetAllAsync(); //edited
    Task<List<ProductResponse>> FindAllAsync(Expression<Func<Product,bool>> condition);//edited
    Task<ProductResponse?> FindAsync(Expression<Func<Product,bool>> condition);
    Task<ProductResponse> AddAsync(AddProductRequest product);//edited
    Task<bool> UpdateAsync(Guid productId, UpdateProductRequest product);
    Task<bool> DeleteAsync(Guid id);
}
