using AutoMapper;
using BusinessLogicLayer.DTO;
using BusinessLogicLayer.ServiceContracts;
using CoreLayer.Entities;
using CoreLayer.RabbitMQ;
using CoreLayer.Repositories;
using System.Linq.Expressions;

namespace BusinessLogicLayer.Services;

public class ProductsService : IProductsService
{
    private readonly IProductRepository _productsRepository;
    private readonly IRabbitMQPublisher _rabbitMQPublisher;
    private readonly IMapper _mapper;

    public ProductsService(IProductRepository productRepository, IMapper mapper, IRabbitMQPublisher rabbitMQPublisher)
    {
        _productsRepository = productRepository;
        _mapper = mapper;
        _rabbitMQPublisher = rabbitMQPublisher;
    }
    public async Task<ProductResponse?> FindAsync(Expression<Func<Product, bool>> condition)
    {
        Product? product = await _productsRepository.FindAsync(condition);
        if (product == null)
        {
            throw new ArgumentException("Invalid Product ID");
        }
        return _mapper.Map<ProductResponse>(product);
    }
    public async Task<ProductResponse> AddAsync(AddProductRequest addProductRequest)
    {
        Product product = _mapper.Map<Product>(addProductRequest);
        Product addedProduct = await _productsRepository.AddAsync(product);
        return _mapper.Map<ProductResponse>(addedProduct);
    }
    public async Task<bool> DeleteAsync(Guid id)
    {
        bool isDeleted = await _productsRepository.DeleteAsync(id);
        if (isDeleted)
        {

            var message = new ProductDeletionMessage(id, null);

            var headers = new Dictionary<string, object>()
            {
                {"event","product.delete" },
                {"rowCount",1 }
            };


            await _rabbitMQPublisher.Publish(headers, message);
        }
        return isDeleted;
    }
    public async Task<List<ProductResponse>> GetAllAsync()
    {
        IEnumerable<Product> products = await _productsRepository.GetAllAsync();
        return _mapper.Map<IEnumerable<ProductResponse>>(products).ToList();
    }
    public async Task<List<ProductResponse>> FindAllAsync(Expression<Func<Product, bool>> condition)
    {
        IEnumerable<Product> products = await _productsRepository.FindAllAsync(condition);
        return _mapper.Map<IEnumerable<ProductResponse>>(products).ToList();
    }
    public async Task<bool> UpdateAsync(Guid productId, UpdateProductRequest updateProductRequest)
    {



        Product? existingProduct = await _productsRepository.FindAsync(p => p.ID == productId);
        if (existingProduct == null)
        {
            return false;
        }



        existingProduct.Name = updateProductRequest.Name;
        existingProduct.UnitPrice = updateProductRequest.UnitPrice;
        existingProduct.QuantityInStock = updateProductRequest.QuantityInStock;
        existingProduct.Category = updateProductRequest.Category.ToString();


        var message = new ProductNameUpdateMessage(productId, updateProductRequest.Name);

        var headers = new Dictionary<string, object>()
         {
              {"event","product.update" },
               {"rowCount",1 }
         };

        await _rabbitMQPublisher.Publish(headers, message);
       

        await _productsRepository.SaveChangesAsync();

        return true;
    }
}
