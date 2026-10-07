using API.Dtos.Production;
using API.Services.Production;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductionController : ApiControllerBase
    {
        private readonly IProductionService _productionService;

        public ProductionController(IProductionService productionService)
        {
            _productionService = productionService;
        }

        [HttpGet]
        public async Task<ActionResult<List<ProductionDto>>> GetAll(CancellationToken cancellationToken)
        {
            var result = await _productionService.GetAllAsync(
                cancellationToken);

            if (!result.IsSuccess)
            {
                return HandleError(result);
            }

            return Ok(result.Value);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProductionDto>> GetById(
            [FromRoute] int id,
            CancellationToken cancellationToken)
        {
            var result = await _productionService.GetByIdAsync(
                id,
                cancellationToken);

            if (!result.IsSuccess)
            {
                return HandleError(result);
            }

            return Ok(result.Value);
        }

        [HttpGet("product/{productId:int}")]
        public async Task<ActionResult<List<ProductionDto>>> GetByProductId(
            [FromRoute] int productId,
            CancellationToken cancellationToken)
        {
            var result = await _productionService.GetByProductIdAsync(
                productId,
                cancellationToken);

            if (!result.IsSuccess)
            {
                return HandleError(result);
            }

            return Ok(result.Value);
        }

        [HttpPost]
        public async Task<ActionResult<ProductionDto>> Create(
            [FromBody] ProductionPostDto productionPostDto,
            CancellationToken cancellationToken)
        {
            var result = await _productionService.CreateAsync(
                productionPostDto,
                cancellationToken);

            if (!result.IsSuccess)
            {
                return HandleError(result);
            }

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.Value!.Id },
                result.Value);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<ProductionDto>> Update(
            [FromRoute] int id,
            [FromBody] ProductionUpdateDto productionUpdateDto,
            CancellationToken cancellationToken)
        {
            var result = await _productionService.UpdateAsync(
                id,
                productionUpdateDto,
                cancellationToken);

            if (!result.IsSuccess)
            {
                return HandleError(result);
            }

            return Ok(result.Value);
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult<ProductionDto>> Delete(
            [FromRoute] int id,
            CancellationToken cancellationToken)
        {
            var result = await _productionService.DeleteAsync(
                id,
                cancellationToken);

            if (!result.IsSuccess)
            {
                return HandleError(result);
            }

            return Ok(result.Value);
        }

    }
}