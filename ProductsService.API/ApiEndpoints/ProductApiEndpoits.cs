using BusinessLogicLayer.DTO;
using BusinessLogicLayer.ServiceContracts;
using FluentValidation;

namespace ProductsService.API.ApiEndpoints;

public static class ProductApiEndpoits
{
    public static IEndpointRouteBuilder MapProductApiEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/products", async (IProductsService productService) =>
        {
           
            IEnumerable<ProductResponse> productsResponses = await productService.GetAllAsync();
            return Results.Ok(productsResponses);
        });


        app.MapGet("/api/products/search/product-id/{ProductId}", async (IProductsService productService, Guid ProductId) =>
        {
            //await Task.Delay(100);
            //throw new NotImplementedException();

            ProductResponse? productsResponse = await productService.FindAsync(p => p.ID == ProductId);
            if (productsResponse is null)
            {
                return Results.NotFound();
            }
            return Results.Ok(productsResponse);
        });

        app.MapGet("/api/products/search/{SearchString}", async (IProductsService productService, string SearchString) =>
        {
            IEnumerable<ProductResponse> productsByProductName = await productService.FindAllAsync(p => p.Name != null && p.Name.Contains(SearchString));
            IEnumerable<ProductResponse> productsByCategory = await productService.FindAllAsync(p => p.Category != null && p.Category.Contains(SearchString));
            var products = productsByProductName.Union(productsByCategory);


            return Results.Ok(products);
        });


        app.MapDelete("/api/products/{ProductId}", async (IProductsService productService, Guid ProductId) =>
        {
            bool isDeleted = await productService.DeleteAsync(ProductId);
            return isDeleted
            ? Results.NoContent()
            : Results.NotFound();
        });

        app.MapPost("/api/products", async (IProductsService productService, AddProductRequest addProductRequest, IValidator<AddProductRequest> validator) =>
        {
            var validationResult = await validator.ValidateAsync(addProductRequest);
            if (!validationResult.IsValid)
            {
                Dictionary<string, string[]> errors = validationResult.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(grp => grp.Key,
                grp => grp.Select(err => err.ErrorMessage).ToArray());

                return Results.ValidationProblem(errors);
            }

            ProductResponse productResponse = await productService.AddAsync(addProductRequest);
            return Results.Created($"api/products/search/product-id/{productResponse.ID}",productResponse);
        });

        app.MapPut("/api/products/{ProductId}", async (IProductsService productService,Guid ProductId ,UpdateProductRequest updateProductRequest, IValidator<UpdateProductRequest> validator) =>
        {
            var validationResult = await validator.ValidateAsync(updateProductRequest);
            if (!validationResult.IsValid)
            {
                Dictionary<string, string[]> errors = validationResult.Errors
               .GroupBy(e => e.PropertyName)
                .ToDictionary(grp => grp.Key,
                 grp => grp.Select(err => err.ErrorMessage).ToArray());
                return Results.ValidationProblem(errors);
            }

            bool isUpdated = await productService.UpdateAsync(ProductId, updateProductRequest);
            return isUpdated
           ? Results.NoContent()
           : Results.NotFound();
        });

        return app;
    }
}
