using API.Dtos.Product;
using API.Interfaces;
using API.Mappers;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/products")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductRepository _productService;

        public ProductController(IProductRepository contextProduct)
        {
            _productService = contextProduct;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var products = await _productService.GetAllAsync(cancellationToken);

            return Ok(products);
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
            var product = productPostDto.FromProductPostDtoToProduct();
            await _productService.CreateAsync(product, cancellationToken);

            var dto = await _productService.GetByIdAsync(product.Id, cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { id = dto!.Id },
                dto
            );
        }

        [HttpPut]
        [Route("{id:int}")]
        public async Task<ActionResult<ProductDto>> Update([FromRoute] int id, ProductUpdateDto productUpdateDto, CancellationToken cancellationToken)
        {
            var product = await _productService.UpdateAsync(id, productUpdateDto, cancellationToken);

            if (product == null) return NotFound();
            
            var productDto = await _productService.GetByIdAsync(product.Id, cancellationToken);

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