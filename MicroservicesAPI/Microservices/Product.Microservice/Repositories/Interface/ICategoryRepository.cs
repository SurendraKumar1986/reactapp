using Product.Microservice.Entities;

namespace Product.Microservice.Repositories.Interface
{
    public interface ICategoryRepository
    {
        Task<Result> GetAllAsync();
        Task<Result> GetByIdAsync(int Id);
        Task<Result> AddAsync(GroceryCategory product);
        Task<Result> UpdateAsync(GroceryCategory product);
        Task<Result> DeleteAsync(int id);
        Task SaveAsync();
    }
}
