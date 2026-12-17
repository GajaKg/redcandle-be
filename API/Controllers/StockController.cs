using API.Dtos.Stock;
using API.Infrastructure.ErrorHandling;
using API.Services.Stock;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StockController : ApiControllerBase
    {
        private readonly IStockService _stockService;

        public StockController(IStockService stockService)
        {
            _stockService = stockService;
        }

        [HttpGet]
        public async Task<ActionResult> GetAll(CancellationToken cancellationToken)
        {
            var result = await _stockService.GetByAllAsync(cancellationToken);

            if (!result.IsSuccess)
            {
                return HandleError(result);
            }

            return Ok(result.Value);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<StockDto>> GetById([FromRoute] int id, CancellationToken cancellationToken)
        {
            Result<StockDto>? result = await _stockService.GetByIdAsync(id, cancellationToken);
            if (!result.IsSuccess)
            {
                return HandleError(result);
            }
            return Ok(result.Value);
        }

        [HttpGet("product/{productId:int}")]
        public async Task<ActionResult<StockDto>> GetByProductId([FromRoute] int productId, CancellationToken cancellationToken)
        {
            Result<StockDto>? result = await _stockService.GetByProductIdAsync(productId, cancellationToken);
            if (!result.IsSuccess)
            {
                return HandleError(result);
            }

            return Ok(result.Value);
        }

        [HttpPost]
        public async Task<ActionResult<StockDto>> Create([FromBody] StockPostDto stockPostDto, CancellationToken cancellationToken)
        {
            Result<StockDto>? result = await _stockService.CreateAsync(stockPostDto, cancellationToken);
            
            if (!result.IsSuccess)
            {
                return HandleError(result);
            }

            return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<StockDto>> Update([FromRoute] int id, [FromBody] StockUpdateDto stockUpdateDto, CancellationToken cancellationToken)
        {
            Result<StockDto>? result = await _stockService.UpdateAsync(id, stockUpdateDto, cancellationToken);
            if (!result.IsSuccess)
            {
                return HandleError(result);
            }

            return Ok(result.Value);
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult<StockDto>> Delete([FromRoute] int id, CancellationToken cancellationToken)
        {
            Result<StockDto>? result = await _stockService.DeleteAsync(id, cancellationToken);
            if (!result.IsSuccess)
            {
                return HandleError(result);
            }
            return Ok(result.Value);
        }
    }
}