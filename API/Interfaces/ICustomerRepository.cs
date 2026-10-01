using API.Dtos.Customer;
using API.Helpers;
using API.Entities;

namespace API.Interfaces
{
    public interface ICustomerRepository
    {
        Task<PagedList<CustomerDto>> GetAllAsync(OrderByParams orderByParams);
        Task<CustomerDto?> GetByIdAsync(int id);
        Task<CustomerWithOrdersDto?> GetOrdersByCustomerIdAsync(int id, OrderByParams orderByParams);
        Task<Customer?> CreateAsync(Customer customer);
        Task<Customer?> UpdateAsync(int id, CustomerUpdateDto customerUpdateDto);
        Task<Customer?> DeleteAsync(int id);
        Task<bool> CustomerExistsAsync(int id, CancellationToken cancellationToken);
        Task<bool> CustomerNameExistsAsync(string name, CancellationToken cancellationToken);
    }
}