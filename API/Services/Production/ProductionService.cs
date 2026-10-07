using API.Dtos.Production;
using API.Infrastructure.ErrorHandling;
using API.Interfaces;
using API.Mappers;
using API.Entities;

namespace API.Services.Production
{
    public class ProductionService : IProductionService
    {
        private readonly IProductionRepository _productionRepository;
        private readonly IProductRepository _productRepository;
        private readonly IStockRepository _stockRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ProductionService(
           IProductionRepository productionRepository,
           IProductRepository productRepository,
           IStockRepository stockRepository,
           IUnitOfWork unitOfWork)
        {
            _productionRepository = productionRepository;
            _productRepository = productRepository;
            _stockRepository = stockRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<ProductionDto>> CreateAsync(ProductionPostDto productionPostDto, CancellationToken cancellationToken)
        {
            if (productionPostDto.Quantity <= 0)
            {
                return Result<ProductionDto>.Failure(
                    ResultErrors.ValidationError("Production quantity must be greater than zero."));
            }

            bool productExists = await _productRepository.ProductExistsAsync(productionPostDto.ProductId, cancellationToken);

            if (!productExists)
            {
                return Result<ProductionDto>.Failure(
                    ResultErrors.RecordNotFound($"Product Id: {productionPostDto.ProductId}"));
            }

            Entities.Stock? stock = await _stockRepository.GetByProductIdAsync(productionPostDto.ProductId, cancellationToken);

            if (stock is null)
            {
                return Result<ProductionDto>.Failure(
                    ResultErrors.RecordNotFound($"Stock for Product Id: {productionPostDto.ProductId}"));
            }

            Entities.Production production = productionPostDto.ToProduction();

            stock.Quantity += production.Quantity;

            await _productionRepository.CreateAsync(production, cancellationToken);

            await _stockRepository.UpdateAsync(stock.Id, stock, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            ProductionDto? productionDto = await _productionRepository.GetByIdAsync(production.Id, cancellationToken);

            if (productionDto is null)
            {
                return Result<ProductionDto>.Failure(
                    ResultErrors.RecordNotFound($"Production Id: {production.Id}"));
            }

            return Result<ProductionDto>.Success(productionDto);
        }

        public async Task<Result<ProductionDto>> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            ProductionDto? production = await _productionRepository.GetByIdAsync(id, cancellationToken);

            if (production is null)
            {
                return Result<ProductionDto>.Failure(
                    ResultErrors.RecordNotFound($"Production Id: {id}"));
            }

            return Result<ProductionDto>.Success(production);
        }

        public async Task<Result<List<ProductionDto>>> GetAllAsync(CancellationToken cancellationToken)
        {
            List<ProductionDto>? productions = await _productionRepository.GetAllAsync(cancellationToken);

            return Result<List<ProductionDto>>.Success(productions);
        }

        public async Task<Result<List<ProductionDto>>> GetByProductIdAsync(int productId, CancellationToken cancellationToken)
        {
            bool productExists = await _productRepository.ProductExistsAsync(productId, cancellationToken);

            if (!productExists)
            {
                return Result<List<ProductionDto>>.Failure(
                    ResultErrors.RecordNotFound($"Product Id: {productId}"));
            }

            List<ProductionDto>? productions = await _productionRepository.GetByProductIdAsync(productId, cancellationToken);

            return Result<List<ProductionDto>>.Success(productions);
        }

        public async Task<Result<ProductionDto>> UpdateAsync(int id, ProductionUpdateDto productionUpdateDto, CancellationToken cancellationToken)
        {
            if (productionUpdateDto.Quantity <= 0)
            {
                return Result<ProductionDto>.Failure(
                    ResultErrors.ValidationError(
                        "Production quantity must be greater than zero."));
            }

            Entities.Production? production = await _productionRepository.GetEntityByIdAsync(id, cancellationToken);

            if (production is null)
            {
                return Result<ProductionDto>.Failure(
                    ResultErrors.RecordNotFound(
                        $"Production Id: {id}"));
            }

            Entities.Stock? stock = await _stockRepository.GetByProductIdAsync(production.ProductId, cancellationToken);

            if (stock is null)
            {
                return Result<ProductionDto>.Failure(
                    ResultErrors.RecordNotFound(
                        $"Stock for Product Id: {production.ProductId}"));
            }

            int quantityDifference = productionUpdateDto.Quantity - production.Quantity;

            if (stock.Quantity + quantityDifference < 0)
            {
                return Result<ProductionDto>.Failure(
                    ResultErrors.ValidationError(
                        "Stock quantity cannot become negative."));
            }

            stock.Quantity += quantityDifference;

            var updatedProduction = new Entities.Production
            {
                Id = production.Id,
                ProductId = production.ProductId,
                Quantity = productionUpdateDto.Quantity,
                ProducedAt = production.ProducedAt
            };

            await _productionRepository.UpdateAsync(id, updatedProduction, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            ProductionDto? productionDto = await _productionRepository.GetByIdAsync(id, cancellationToken);

            if (productionDto is null)
            {
                return Result<ProductionDto>.Failure(
                    ResultErrors.RecordNotFound(
                        $"Production Id: {id}"));
            }

            return Result<ProductionDto>.Success(productionDto);
        }

        public async Task<Result<ProductionDto>> DeleteAsync(int id, CancellationToken cancellationToken)
        {
            ProductionDto? production = await _productionRepository.GetByIdAsync(id, cancellationToken);

            if (production is null)
            {
                return Result<ProductionDto>.Failure(
                    ResultErrors.RecordNotFound(
                        $"Production Id: {id}"));
            }

            Entities.Stock? stock = await _stockRepository.GetByProductIdAsync(production.ProductId, cancellationToken);

            if (stock is null)
            {
                return Result<ProductionDto>.Failure(
                    ResultErrors.RecordNotFound(
                        $"Stock for Product Id: {production.ProductId}"));
            }

            if (stock.Quantity < production.Quantity)
            {
                return Result<ProductionDto>.Failure(
                    ResultErrors.ValidationError(
                        "Production cannot be deleted because the stock quantity is lower than the production quantity."));
            }

            stock.Quantity -= production.Quantity;

            Entities.Production? deletedProduction = await _productionRepository.DeleteAsync(id, cancellationToken);

            if (deletedProduction is null)
            {
                return Result<ProductionDto>.Failure(
                    ResultErrors.RecordNotFound(
                        $"Production Id: {id}"));
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<ProductionDto>.Success(deletedProduction.ToProductionDto());
        }
    }
}