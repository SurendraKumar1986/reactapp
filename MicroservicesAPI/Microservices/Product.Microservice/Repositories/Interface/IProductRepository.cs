using Product.Microservice.Entities;

namespace Product.Microservice.Repositories.Interface
{
    public interface IProductRepository
    {
        Task<Result> GetAllAsync();
        Task<Result> GetByIdAsync(int Id);
        Task<Result> AddAsync(GroceryProduct product);
        Task<Result> UpdateAsync(GroceryProduct product);
        Task<Result> DeleteAsync(int id);
        Task SaveAsync();
    }
}
