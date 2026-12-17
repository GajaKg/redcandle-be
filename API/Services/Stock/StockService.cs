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

    public StockService(
        IStockRepository stockRepository,
        IProductRepository productRepository)
    {
        _stockRepository = stockRepository;
        _productRepository = productRepository;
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
        var productExists = await _productRepository.ProductExistsAsync(stockPostDto.ProductId, cancellationToken);

        if (!productExists)
        {
            return Result<StockDto>.Failure(
                ResultErrors.RecordNotFound(
                    $"Product Id: {stockPostDto.ProductId}"));
        }

        var existingStock = await _stockRepository.GetByProductIdAsync(stockPostDto.ProductId, cancellationToken);

        if (existingStock is not null)
        {
            return Result<StockDto>.Failure(
                ResultErrors.RecordAlreadyExists(
                    $"Stock for Product Id: {stockPostDto.ProductId}"));
        }

        var stock = stockPostDto.ToStock();

        var createdStock = await _stockRepository.CreateAsync(stock, cancellationToken);

        return Result<StockDto>.Success(createdStock.ToStockDto());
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

    public async Task<Result<StockDto>> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var deletedStock = await _stockRepository.DeleteAsync(id, cancellationToken);

        if (deletedStock is null)
        {
            return Result<StockDto>.Failure(
                ResultErrors.RecordNotFound($"Stock Id: {id}"));
        }

        return Result<StockDto>.Success(deletedStock.ToStockDto());
    }
}