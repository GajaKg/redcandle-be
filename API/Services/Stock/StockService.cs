using API.Dtos.Category;
using API.Dtos.Stock;
using API.Infrastructure.ErrorHandling;
using API.Interfaces;
using API.Mappers;

namespace API.Services.Stock;

public class StockService : IStockService
{
    private readonly IStockRepository _stockRepository;
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;

    public StockService(
        IStockRepository stockRepository,
        ICategoryRepository categoryRepository,
        IProductRepository productRepository,
        IUnitOfWork unitOfWork)
    {
        _stockRepository = stockRepository;
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<IEnumerable<StockDto>>> GetByAllAsync(CancellationToken cancellationToken)
    {
        IEnumerable<StockDto> stockList = await _stockRepository.GetAllAsync(cancellationToken);

        if (stockList is null)
        {
            return Result<IEnumerable<StockDto>>.Failure(ResultErrors.ServerError());
        }

        return Result<IEnumerable<StockDto>>.Success(stockList);
    }

    public async Task<Result<StockDto>> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var stock = await _stockRepository.GetByIdAsync(id, cancellationToken);

        if (stock is null)
        {
            return Result<StockDto>.Failure(ResultErrors.RecordNotFound($"Stock Id: {id}"));
        }

        return Result<StockDto>.Success(stock.ToStockDto());
    }

    public async Task<Result<StockDto>> GetByProductIdAsync(int productId, CancellationToken cancellationToken)
    {
        var stock = await _stockRepository.GetByProductIdAsync(
            productId,
            cancellationToken);

        if (stock is null)
        {
            return Result<StockDto>.Failure(
                ResultErrors.RecordNotFound($"Stock for Product Id: {productId}")
            );
        }

        return Result<StockDto>.Success(stock.ToStockDto());
    }

    public async Task<Result<StockDto>> CreateAsync(StockPostDto stockPostDto, CancellationToken cancellationToken)
    {
        // 1. Validate category
        var categoryExists = await _categoryRepository.CategoryExistsAsync(
            stockPostDto.CategoryId,
            cancellationToken);

        if (!categoryExists)
        {
            return Result<StockDto>.Failure(
                ResultErrors.RecordNotFound(
                    $"Category Id: {stockPostDto.CategoryId}"));
        }

        // 2. Create Product
        var product = new API.Entities.Product
        {
            Name = stockPostDto.ProductName.Trim(),
            CategoryId = stockPostDto.CategoryId
        };

        await _productRepository.CreateAsync(product, cancellationToken);

        // 3. Create Stock and associate it with the new Product
        var stock = new API.Entities.Stock
        {
            Product = product,
            Quantity = stockPostDto.Quantity,
            Reserved = stockPostDto.Reserved
        };

        await _stockRepository.CreateAsync(stock, cancellationToken);

        // 4. Commit both inserts together
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // 5. Reload with Product and Category
        var createdStock = await _stockRepository.GetByIdTrackedAsync(
            stock.Id,
            cancellationToken);

        if (createdStock is null)
        {
            return Result<StockDto>.Failure(ResultErrors.ServerError());
        }

        var response = new StockDto
        {
            Id = createdStock.Id,
            Quantity = createdStock.Quantity,
            Reserved = createdStock.Reserved,
            Product = new Dtos.Product.ProductDto
            {
                Id = createdStock.Product.Id,
                Name = createdStock.Product.Name,
                Category = new StockCategoryDto(
                   createdStock.Product.Category.Id,
                   createdStock.Product.Category.Name)
            }
        };

        return Result<StockDto>.Success(response);
    }

    public async Task<Result<StockDto>> UpdateAsync(int id, StockUpdateDto stockUpdateDto, CancellationToken cancellationToken)
    {
        var stock = await _stockRepository.GetByIdTrackedAsync(id, cancellationToken);

        if (stock is null)
        {
            return Result<StockDto>.Failure(
                ResultErrors.RecordNotFound($"Stock Id: {id}"));
        }

        if (stockUpdateDto.Quantity < 0 || stockUpdateDto.Reserved < 0)
        {
            return Result<StockDto>.Failure(
                ResultErrors.ValidationError("Vrednosti 'na stanju' i 'rezervisano ne smeju biti negativne'"));
        }

        if (stockUpdateDto.Product is null)
        {
            return Result<StockDto>.Failure(
                ResultErrors.ServerError());
        }

        // Update Stock
        stock.Quantity = stockUpdateDto.Quantity;
        stock.Reserved = stockUpdateDto.Reserved;

        // Update related Product
        stock.Product.Name = stockUpdateDto.Product.Name;
        stock.Product.CategoryId = stockUpdateDto.Product.CategoryId;

        await _stockRepository.SaveChangesAsync(cancellationToken);

        await _stockRepository.LoadCategoryAsync(stock.Product, cancellationToken);

        var response = new StockDto
        {
            Id = stock.Id,
            Quantity = stock.Quantity,
            Reserved = stock.Reserved,
            Product = new Dtos.Product.ProductDto
            {
                Id = stock.Product.Id,
                Name = stock.Product.Name,
                Category = new StockCategoryDto(
                    stock.Product.Category.Id,
                    stock.Product.Category.Name)
            }
        };

        return Result<StockDto>.Success(response);
    }

    public async Task<Result<int>> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        // 1. Load Stock, Product and Category
        var stock = await _stockRepository.GetByIdTrackedAsync(
            id, cancellationToken);

        if (stock is null)
        {
            return Result<int>.Failure(
                ResultErrors.RecordNotFound($"Stock Id: {id}"));
        }

        // 2. Prepare response before deletion
        var response = stock.ToStockDto();

        // 3. Remove Stock
        _stockRepository.Delete(stock);

        // 4. Remove associated Product
        _productRepository.Delete(stock.Product);

        // 5. Commit both deletions
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<int>.Success(response.Id);
    }
}