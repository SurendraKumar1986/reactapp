using Products.Microservice.Entities;

namespace Products.Microservice.Repositories.Interface
{
    public interface IProductRepository
    {
        Task<Result> GetAllAsync();
        Task<Result> GetByIdAsync(int ProductId);
        Task<Result> AddAsync(Product product);
        Task<Result> UpdateAsync(Product product);
        Task<Result> DeleteAsync(int ProductId);
        Task SaveAsync();
    }
}
