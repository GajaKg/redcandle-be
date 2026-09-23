using API.Dtos.Customer;
using API.Helpers;
using API.Entities;
using API.Infrastructure.ErrorHandling;

namespace API.Services.CustomerService
{
    public interface ICustomerService
    {
        Task<Result<PagedList<CustomerDto>>> GetAllAsync(OrderByParams orderByParams);
        Task<Result<CustomerDto>> CreateAsync(CustomerPostDto customerPostDto, CancellationToken cancellationToken);
    }
}