using Products.Microservice.Entities;

namespace Products.Microservice.Repositories.Interface
{
    public interface ICategoryRepository
    {
        Task<Result> GetAllAsync();
        Task<Result> GetByIdAsync(int CategoryId);
        Task<Result> AddAsync(Category category);
        Task<Result> UpdateAsync(Category category);
        Task<Result> DeleteAsync(int CategoryId);
        Task SaveAsync();
    }
}
