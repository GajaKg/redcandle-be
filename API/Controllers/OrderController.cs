using API.Dtos.Order;
using API.Infrastructure.ErrorHandling;
using API.Services.OrderService;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace API.Controllers
{
    [Route("api/orders")]
    [ApiController]
    public class OrderController : ApiControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<ActionResult<OrderDto>> GetById([FromRoute] int id, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid) return BadRequest();

            var result = await _orderService.GetByIdAsync(id, cancellationToken);

            if (!result.IsSuccess)
            {
                return HandleError(result);
            }

            return Ok(result.Value);
        }

        [HttpGet]
        [Route("client-orders/{clientId}")]
        public async Task<ActionResult<List<OrderDto>>> GetOrdersByClientId([FromRoute] int clientId, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid) return BadRequest();

            var result = await _orderService.GetOrdersByClientIdAsync(clientId, cancellationToken);

            if (!result.IsSuccess)
            {
                return HandleError(result);
            }

            return Ok(result.Value);
        }

        [HttpGet]
        public async Task<ActionResult<List<OrderDto>>> GetAll(CancellationToken cancellationToken)
        {
            var result = await _orderService.GetAllAsync(cancellationToken);

            if (!result.IsSuccess)
            {
                return HandleError(result);
            }

            return Ok(result.Value);
        }

        [HttpPost]
        public async Task<ActionResult<OrderDto>> Create([FromBody] OrderPostDto orderPostDto, CancellationToken cancellationToken)
        {
            // if (!ModelState.IsValid) return BadRequest();

            var result = await _orderService.CreateAsync(orderPostDto, cancellationToken);

            if (!result.IsSuccess)
            {
                return HandleError(result);
            }

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.Value!.Id },
                result.Value);
        }

        [HttpPut]
        [Route("{id:int}")]
        public async Task<ActionResult<OrderDto>> Update(int id, OrderUpdateDto orderUpdateDto, CancellationToken cancellationToken)
        {
            Result<OrderDto?>? result = await _orderService.UpdateAsync(id, orderUpdateDto, cancellationToken);

            if (!result.IsSuccess)
            {
                return HandleError(result);
            }

            return Ok(result.Value);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken)
        {
            var result = await _orderService.DeleteAsync(id, cancellationToken);

            if (!result.IsSuccess)
            {
                return HandleError(result);
            }

            return Ok(result.Value);
        }
    }
}