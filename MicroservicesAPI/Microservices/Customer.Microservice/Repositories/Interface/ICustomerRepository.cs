using Customer.Microservice.Entities;

namespace Customer.Microservice.Repositories.Interface
{
    public interface ICustomerRepository
    {
        Task<Result> GetAllAsync();
        Task<Result> GetByIdAsync(int Id);
        Task<Result> AddAsync(CustomerModel customer);
        Task<Result> UpdateAsync(CustomerModel customer);
        Task<Result> DeleteAsync(int id);
        Task SaveAsync();
    }
}
