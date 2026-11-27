
using Order.Microservice.Entities;

namespace Order.Microservice.Repositories.Interface
{
    public interface IOrderRepository
    {
        Task<Result> GetAllAsync();
        Task<Result> GetByIdAsync(int id);
        Task<Result> AddAsync(OrderModel order);
        Task<Result> UpdateAsync(OrderModel order);
        Task<Result> DeleteAsync(int id);
    }
}
