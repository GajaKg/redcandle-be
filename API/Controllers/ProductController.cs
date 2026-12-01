using API.Dtos.Product;
using API.Infrastructure.ErrorHandling;
using API.Mappers;
using API.Services.Product;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/products")]
    [ApiController]
    public class ProductController : ApiControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService contextProduct)
        {
            _productService = contextProduct;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            Result<List<ProductDto>> result = await _productService.GetAllAsync(cancellationToken);

            if (!result.IsSuccess)
            {
                return HandleError(result);
            }

            return Ok(result.Value);
        }

        [HttpGet]
        [Route("{id:int}")]
        public async Task<IActionResult> GetById([FromRoute] int id, CancellationToken cancellationToken)
        {
            var product = await _productService.GetByIdAsync(id, cancellationToken);

            if (product == null)
            {
                return NotFound();
            }

            return Ok(product);
        }

        [HttpPost]
        public async Task<IActionResult> Create(ProductPostDto productPostDto, CancellationToken cancellationToken)
        {
            // var product = productPostDto.FromProductPostDtoToProduct();
            var savedProduct = await _productService.CreateAsync(productPostDto, cancellationToken);
            
            if (!savedProduct.IsSuccess)
            {
                return HandleError(savedProduct);
            }

            Result<ProductDto> result = await _productService.GetByIdAsync(savedProduct.Value!.Id, cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.Value?.Id },
                result.Value
            );
        }

        [HttpPut]
        [Route("{id:int}")]
        public async Task<ActionResult<ProductDto>> Update([FromRoute] int id, ProductUpdateDto productUpdateDto, CancellationToken cancellationToken)
        {
            Result<ProductDto> result = await _productService.UpdateAsync(id, productUpdateDto, cancellationToken);

            if (result.IsSuccess) return HandleError<ProductDto>(result);

            var productDto = await _productService.GetByIdAsync(result.Value!.Id, cancellationToken);

            return Ok(productDto);
        }

        [HttpDelete]
        [Route("{id:int}")]
        public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken)
        {
            var product = await _productService.DeleteAsync(id, cancellationToken);

            if (product == null) return NotFound();

            return NoContent();
        }
    }
}