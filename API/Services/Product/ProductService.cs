using API.Dtos.Product;
using API.Infrastructure.ErrorHandling;
using API.Interfaces;
using API.Mappers;

namespace API.Services.Product
{

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;

    public ProductService(
        IProductRepository productRepository,
        ICategoryRepository categoryRepository)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<Result<List<ProductDto>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var products = await _productRepository.GetAllAsync(cancellationToken);

        return Result<List<ProductDto>>.Success(products);
    }

    public async Task<Result<ProductDto>> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(id, cancellationToken);

        if (product is null)
        {
            return Result<ProductDto>.Failure(
                ResultErrors.RecordNotFound(
                    $"Product Id: {id}"));
        }

        return Result<ProductDto>.Success(product);
    }

    public async Task<Result<ProductDto>> CreateAsync(ProductPostDto productPostDto, CancellationToken cancellationToken)
    {
        var categoryExists = await _categoryRepository.CategoryExistsAsync(
            productPostDto.CategoryId,
            cancellationToken);

        if (!categoryExists)
        {
            return Result<ProductDto>.Failure(
                ResultErrors.RecordNotFound(
                    $"Category Id: {productPostDto.CategoryId}"));
        }

        if (string.IsNullOrWhiteSpace(productPostDto.Name))
        {
            return Result<ProductDto>.Failure(
                ResultErrors.ValidationError(
                    "Product name is required."));
        }

        if (productPostDto.StockCapacity < 0)
        {
            return Result<ProductDto>.Failure(
                ResultErrors.ValidationError(
                    "Stock capacity cannot be negative."));
        }

        if (productPostDto.Reserved < 0)
        {
            return Result<ProductDto>.Failure(
                ResultErrors.ValidationError(
                    "Reserved quantity cannot be negative."));
        }

        if (productPostDto.Reserved > productPostDto.StockCapacity)
        {
            return Result<ProductDto>.Failure(
                ResultErrors.ValidationError(
                    "Reserved quantity cannot exceed stock capacity."));
        }

        var product = productPostDto.ToProductFromPostDto();

        var createdProduct = await _productRepository.CreateAsync(product, cancellationToken);

        var productDto = await _productRepository.GetByIdAsync(createdProduct.Id, cancellationToken);

        if (productDto is null)
        {
            return Result<ProductDto>.Failure(
                ResultErrors.RecordNotFound(
                    $"Product Id: {createdProduct.Id}"));
        }

        return Result<ProductDto>.Success(productDto);
    }

    public async Task<Result<ProductDto>> UpdateAsync(int id, ProductUpdateDto productUpdateDto, CancellationToken cancellationToken)
    {
        var categoryExists = await _categoryRepository.CategoryExistsAsync(
            productUpdateDto.CategoryId,
            cancellationToken);

        if (!categoryExists)
        {
            return Result<ProductDto>.Failure(
                ResultErrors.RecordNotFound(
                    $"Category Id: {productUpdateDto.CategoryId}"));
        }

        if (string.IsNullOrWhiteSpace(productUpdateDto.Name))
        {
            return Result<ProductDto>.Failure(
                ResultErrors.ValidationError(
                    "Product name is required."));
        }

        if (productUpdateDto.StockCapacity < 0)
        {
            return Result<ProductDto>.Failure(
                ResultErrors.ValidationError(
                    "Stock capacity cannot be negative."));
        }

        if (productUpdateDto.Reserved < 0)
        {
            return Result<ProductDto>.Failure(
                ResultErrors.ValidationError(
                    "Reserved quantity cannot be negative."));
        }

        if (productUpdateDto.Reserved > productUpdateDto.StockCapacity)
        {
            return Result<ProductDto>.Failure(
                ResultErrors.ValidationError(
                    "Reserved quantity cannot exceed stock capacity."));
        }

        var updatedProduct = await _productRepository.UpdateAsync(
            id,
            productUpdateDto,
            cancellationToken);

        if (updatedProduct is null)
        {
            return Result<ProductDto>.Failure(
                ResultErrors.RecordNotFound(
                    $"Product Id: {id}"));
        }

        var productDto = await _productRepository.GetByIdAsync(
            id,
            cancellationToken);

        if (productDto is null)
        {
            return Result<ProductDto>.Failure(
                ResultErrors.RecordNotFound(
                    $"Product Id: {id}"));
        }

        return Result<ProductDto>.Success(productDto);
    }

    public async Task<Result<ProductDto>> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
        // var deletedProduct = await _productRepository.Delete(
        //     id,
        //     cancellationToken);

        // if (deletedProduct is null)
        // {
        //     return Result<ProductDto>.Failure(
        //         ResultErrors.RecordNotFound(
        //             $"Product Id: {id}"));
        // }

        // return Result<ProductDto>.Success(
        //     deletedProduct.ToProductDto());
    }
}
}