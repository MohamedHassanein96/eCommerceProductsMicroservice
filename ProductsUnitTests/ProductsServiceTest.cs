using AutoFixture;
using AutoMapper;
using BusinessLogicLayer.DTO;
using CoreLayer.Entities;
using CoreLayer.RabbitMQ;
using CoreLayer.Repositories;
using FluentAssertions;
using FluentValidation;
using Moq;
using System.Linq.Expressions;


namespace ProductsUnitTests
{
    public class ProductsServiceTests
    {
        private readonly Mock<IProductRepository> _productsRepositoryMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly Mock<IValidator<AddProductRequest>> _productAddRequestValidatorMock;
        private readonly Mock<IValidator<UpdateProductRequest>> _productUpdateRequestValidatorMock;
        private readonly Mock<IRabbitMQPublisher> _rabbitMQPublisherMock;
        private readonly BusinessLogicLayer.Services.ProductsService _productsService;
        private readonly Fixture _fixture;

        public ProductsServiceTests()
        {
            _productsRepositoryMock = new Mock<IProductRepository>();
            _mapperMock = new Mock<IMapper>();
            _productAddRequestValidatorMock = new Mock<IValidator<AddProductRequest>>();
            _productUpdateRequestValidatorMock = new Mock<IValidator<UpdateProductRequest>>();
            _rabbitMQPublisherMock = new Mock<IRabbitMQPublisher>();
            _fixture = new Fixture();

            _productsService = new BusinessLogicLayer.Services.ProductsService(_productsRepositoryMock.Object, _mapperMock.Object, _rabbitMQPublisherMock.Object);

        }


        [Fact]
        public async Task AddProduct_ShouldAddProductSuccessfully()
        {
            // Arrange
            var productAddRequest = _fixture.Create<AddProductRequest>();
            var product = _fixture.Create<Product>();
            var addedProduct = _fixture.Create<Product>();
            var productResponse = _fixture.Create<ProductResponse>();

            _mapperMock
                .Setup(m => m.Map<Product>(productAddRequest))
                .Returns(product);

            _productsRepositoryMock
                .Setup(repo => repo.AddAsync(product))
                .ReturnsAsync(addedProduct);

            _mapperMock
                .Setup(m => m.Map<ProductResponse>(addedProduct))
                .Returns(productResponse);

            // Act
            var result = await _productsService.AddAsync(productAddRequest);

            // Assert
            result.Should().NotBeNull();
            result.Should().Be(productResponse);

            _productsRepositoryMock.Verify(
                repo => repo.AddAsync(product),
                Times.Once);

            _mapperMock.Verify(
                m => m.Map<Product>(productAddRequest),
                Times.Once);

            _mapperMock.Verify(
                m => m.Map<ProductResponse>(addedProduct),
                Times.Once);
        }










        [Fact]
        public async Task DeleteProduct_ShouldReturnTrueWhenProductIsDeleted()
        {
            // Arrange
            var productId = _fixture.Create<Guid>();

            _productsRepositoryMock
                .Setup(repo => repo.DeleteAsync(productId))
                .ReturnsAsync(true);

            _rabbitMQPublisherMock
                .Setup(publisher => publisher.Publish(
                    It.IsAny<Dictionary<string, object>>(),
                    It.IsAny<ProductDeletionMessage>()))
                .Returns(Task.CompletedTask);

            // Act
            var result = await _productsService.DeleteAsync(productId);

            // Assert
            result.Should().BeTrue();

            _productsRepositoryMock.Verify(
                repo => repo.DeleteAsync(productId),
                Times.Once);

            _rabbitMQPublisherMock.Verify(
                publisher => publisher.Publish(
                    It.IsAny<Dictionary<string, object>>(),
                    It.IsAny<ProductDeletionMessage>()),
                Times.Once);
        }

        [Fact]
        public async Task DeleteProduct_ShouldReturnFalseWhenProductIsNotDeleted()
        {
            // Arrange
            var productId = _fixture.Create<Guid>();

            _productsRepositoryMock
                .Setup(repo => repo.DeleteAsync(productId))
                .ReturnsAsync(false);

            // Act
            var result = await _productsService.DeleteAsync(productId);

            // Assert
            result.Should().BeFalse();

            _productsRepositoryMock.Verify(
                repo => repo.DeleteAsync(productId),
                Times.Once);

            _rabbitMQPublisherMock.Verify(
                publisher => publisher.Publish(
                    It.IsAny<Dictionary<string, object>>(),
                    It.IsAny<ProductDeletionMessage>()),
                Times.Never);
        }


     




        [Fact]
        public async Task UpdateProduct_ShouldUpdateExistingProduct()
        {
            // Arrange
            var productId = Guid.NewGuid();

            var updateProductRequest = _fixture.Create<UpdateProductRequest>();
            var existingProduct = _fixture.Create<Product>();

            _productsRepositoryMock
                .Setup(repo => repo.FindAsync(It.IsAny<Expression<Func<Product, bool>>>()))
                .ReturnsAsync(existingProduct);

            _rabbitMQPublisherMock
                .Setup(publisher => publisher.Publish(
                    It.IsAny<Dictionary<string, object>>(),
                    It.IsAny<ProductNameUpdateMessage>()))
                .Returns(Task.CompletedTask);

            _productsRepositoryMock
                .Setup(repo => repo.SaveChangesAsync())
                .Returns(Task.CompletedTask);

            // Act
            var result = await _productsService.UpdateAsync(productId, updateProductRequest);

            // Assert
            result.Should().BeTrue();

            existingProduct.Name.Should().Be(updateProductRequest.Name);
            existingProduct.UnitPrice.Should().Be(updateProductRequest.UnitPrice);
            existingProduct.QuantityInStock.Should().Be(updateProductRequest.QuantityInStock);
            existingProduct.Category.Should().Be(updateProductRequest.Category.ToString());

            _productsRepositoryMock.Verify(
                repo => repo.FindAsync(It.IsAny<Expression<Func<Product, bool>>>()),
                Times.Once);

            _rabbitMQPublisherMock.Verify(
                publisher => publisher.Publish(
                    It.IsAny<Dictionary<string, object>>(),
                    It.IsAny<ProductNameUpdateMessage>()),
                Times.Once);

            _productsRepositoryMock.Verify(
                repo => repo.SaveChangesAsync(),
                Times.Once);
        }
        [Fact]
        public async Task UpdateProduct_ShouldReturnFalseWhenProductDoesNotExist()
        {
            // Arrange
            var productId = Guid.NewGuid();
            var updateProductRequest = _fixture.Create<UpdateProductRequest>();

            _productsRepositoryMock
                .Setup(repo => repo.FindAsync(It.IsAny<Expression<Func<Product, bool>>>()))
                .ReturnsAsync((Product?)null);

            // Act
            var result = await _productsService.UpdateAsync(productId, updateProductRequest);

            // Assert
            result.Should().BeFalse();

            _productsRepositoryMock.Verify(
                repo => repo.FindAsync(It.IsAny<Expression<Func<Product, bool>>>()),
                Times.Once);

            _rabbitMQPublisherMock.Verify(
                publisher => publisher.Publish(
                    It.IsAny<Dictionary<string, object>>(),
                    It.IsAny<ProductNameUpdateMessage>()),
                Times.Never);

            _productsRepositoryMock.Verify(
                repo => repo.SaveChangesAsync(),
                Times.Never);
        }
        [Fact]
        public async Task FindProduct_ShouldThrowArgumentExceptionWhenProductDoesNotExist()
        {
            // Arrange
            _productsRepositoryMock
                .Setup(repo => repo.FindAsync(It.IsAny<Expression<Func<Product, bool>>>()))
                .ReturnsAsync((Product?)null);

            // Act
            Func<Task> act = async () =>
                await _productsService.FindAsync(p => p.ID == Guid.NewGuid());

            // Assert
            await act.Should()
                .ThrowAsync<ArgumentException>()
                .WithMessage("Invalid Product ID");

            _mapperMock.Verify(
                mapper => mapper.Map<ProductResponse>(It.IsAny<Product>()),
                Times.Never);
        }
        [Fact]
        public async Task FindProduct_ShouldReturnProductWhenProductExists()
        {
            // Arrange
            var product = _fixture.Create<Product>();
            var productResponse = _fixture.Create<ProductResponse>();

            _productsRepositoryMock
                .Setup(repo => repo.FindAsync(It.IsAny<Expression<Func<Product, bool>>>()))
                .ReturnsAsync(product);

            _mapperMock
                .Setup(mapper => mapper.Map<ProductResponse>(product))
                .Returns(productResponse);

            // Act
            var result = await _productsService.FindAsync(p => p.ID == product.ID);

            // Assert
            result.Should().NotBeNull();
            result.Should().Be(productResponse);

            _productsRepositoryMock.Verify(
                repo => repo.FindAsync(It.IsAny<Expression<Func<Product, bool>>>()),
                Times.Once);

            _mapperMock.Verify(
                mapper => mapper.Map<ProductResponse>(product),
                Times.Once);
        }
        [Fact]
        public async Task GetProducts_ShouldReturnAllProducts()
        {
            // Arrange
            var products = _fixture.CreateMany<Product>(3);
            var productResponses = _fixture.CreateMany<ProductResponse>(3);

            _productsRepositoryMock
                .Setup(repo => repo.GetAllAsync())
                .ReturnsAsync(products);

            _mapperMock
                .Setup(mapper => mapper.Map<IEnumerable<ProductResponse>>(products))
                .Returns(productResponses);

            // Act
            var result = await _productsService.GetAllAsync();

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(3);

            _productsRepositoryMock.Verify(
                repo => repo.GetAllAsync(),
                Times.Once);

            _mapperMock.Verify(
                mapper => mapper.Map<IEnumerable<ProductResponse>>(products),
                Times.Once);
        }
        [Fact]
        public async Task FindAllProducts_ShouldReturnMatchingProducts()
        {
            // Arrange
            var products = _fixture.CreateMany<Product>(3);
            var productResponses = _fixture.CreateMany<ProductResponse>(3);

            _productsRepositoryMock
                .Setup(repo => repo.FindAllAsync(It.IsAny<Expression<Func<Product, bool>>>()))
                .ReturnsAsync(products);

            _mapperMock
                .Setup(mapper => mapper.Map<IEnumerable<ProductResponse>>(products))
                .Returns(productResponses);

            // Act
            var result = await _productsService.FindAllAsync(p => p.QuantityInStock > 0);

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(3);

            _productsRepositoryMock.Verify(
                repo => repo.FindAllAsync(It.IsAny<Expression<Func<Product, bool>>>()),
                Times.Once);

            _mapperMock.Verify(
                mapper => mapper.Map<IEnumerable<ProductResponse>>(products),
                Times.Once);
        }
    }
}