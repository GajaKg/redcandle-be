using API.Dtos.Customer;
using API.Helpers;
using API.Infrastructure.ErrorHandling;
using API.Interfaces;
using API.Mappers;
using API.Services.CustomerService;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/customers")]
    [ApiController]
    public class CustomerController : ApiControllerBase
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly ICustomerService _customerService;
        public CustomerController(ICustomerRepository customerRepository, ICustomerService customerService)
        {
            _customerRepository = customerRepository;
            _customerService = customerService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] OrderByParams orderByParams)
        {
            Result<PagedList<CustomerDto>> result = await _customerService.GetAllAsync(orderByParams);

            if (!result.IsSuccess)
            {
                return HandleError(result);
            }

            return Ok(result.Value);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var customer = await _customerRepository.GetByIdAsync(id);

            if (customer == null) return NotFound();

            return Ok(customer);
        }

        [HttpGet]
        [Route("{customerId}/orders")]
        public async Task<IActionResult> GetOrdersByCustomerId([FromRoute] int customerId, [FromQuery] OrderByParams orderByParams)
        {
            var customer = await _customerRepository.GetOrdersByCustomerIdAsync(customerId, orderByParams);

            if (customer == null) return NotFound();

            return Ok(customer);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CustomerPostDto customerPostDto, CancellationToken cancellationToken)
        {
            var result = await _customerService.CreateAsync(customerPostDto, cancellationToken);
            
            if (!result.IsSuccess)
            {
                return HandleError(result);
            }

            return CreatedAtAction(nameof(GetById), new { Id = result.Value?.Id }, result.Value);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> Update([FromRoute] int id, CustomerUpdateDto customerUpdateDto)
        {
            var customer = await _customerRepository.UpdateAsync(id, customerUpdateDto);

            if (customer == null)
            {
                return NotFound();
            }

            return Ok(customer.ToCustomerDto());
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var customer = await _customerRepository.DeleteAsync(id);

            if (customer == null)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}