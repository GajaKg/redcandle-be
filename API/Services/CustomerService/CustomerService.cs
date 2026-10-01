using API.Dtos.Customer;
using API.Entities;
using API.Helpers;
using API.Infrastructure.ErrorHandling;
using API.Interfaces;
using API.Mappers;

namespace API.Services.CustomerService
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;

        public CustomerService(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task<Result<PagedList<CustomerDto>>> GetAllAsync(OrderByParams orderByParams)
        {
            var customers = await _customerRepository.GetAllAsync(orderByParams);
            return Result<PagedList<CustomerDto>>.Success(customers);
        }

        public async Task<Result<CustomerDto>> CreateAsync(CustomerPostDto customerPostDto, CancellationToken cancellationToken)
        {
            if (await _customerRepository.CustomerNameExistsAsync(customerPostDto.Name, cancellationToken))
            {
                return Result<CustomerDto>.Failure(
                            ResultErrors.RecordAlreadyExists(customerPostDto.Name)
                        );
            }

            var customerModel = customerPostDto.ToCustomerFromPostDto();
            var customer = await _customerRepository.CreateAsync(customerModel);

            if (customer is null)
            {
                return Result<CustomerDto>.Failure(
                            ResultErrors.ServerError()
                        );
            }

            return Result<CustomerDto>.Success(
                customer.ToCustomerDto()
            );


        }
    }
}