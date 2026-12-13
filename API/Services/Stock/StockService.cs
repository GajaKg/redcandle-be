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
        var stock = await _stockRepository.GetByIdAsync(id, cancellationToken);

        if (stock is null)
        {
            return Result<StockDto>.Failure(
                ResultErrors.RecordNotFound($"Stock Id: {id}"));
        }

        stock.Quantity = stockUpdateDto.Quantity;

        var updatedStock = await _stockRepository.UpdateAsync(id, stock, cancellationToken);

        if (updatedStock is null)
        {
            return Result<StockDto>.Failure(
                ResultErrors.RecordNotFound($"Stock Id: {id}"));
        }

        return Result<StockDto>.Success(updatedStock.ToStockDto());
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