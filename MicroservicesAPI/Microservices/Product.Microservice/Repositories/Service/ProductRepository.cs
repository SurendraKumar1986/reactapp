using System.Threading.Tasks;
using Product.Microservice.Data;
using Product.Microservice.Entities;
using Product.Microservice.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Product.Microservice.Repositories.Service
{
    public class ProductRepository : IProductRepository
    {
        public AppProductContext _context { get; }

        public ProductRepository(AppProductContext context)
        {
            _context = context;
        }

        public async Task<Result> GetAllAsync()
        {
            Result result = null;
            try
            {
                var _product = await _context.GroceryProducts.ToListAsync();

                result = new Result() { Results = _product };
            }
            catch (Exception)
            {
                result = new Result()
                {
                    Status = false,
                    SubCode = 500,
                    Message = "Internal Server Error"
                };
            }
            return result;
        }

        public async Task<Result?> GetByIdAsync(int Id)
        {
            Result result = null;
            try
            {
                var _product = await _context.GroceryProducts.Where(x => x.ProductId == Id).FirstOrDefaultAsync();
                result = new Result() { Results = _product };
            }
            catch (Exception)
            {
                result = new Result() { Status = false, SubCode = 500, Message = "Internal Server Error" };
            }
            return result;
        }

        public async Task<Result> AddAsync(GroceryProduct product)
        {
            Result result = null;
            try
            {
                bool isProductExists = await _context.GroceryProducts.AnyAsync(x => x.ProductName == product.ProductName);
                if (!isProductExists)
                {
                    await _context.GroceryProducts.AddAsync(product);
                    await _context.SaveChangesAsync();
                    result = new Result() { Status = true, SubCode = 200, Message = "Successful" };
                }
                else
                    result = new Result() { Status = false, SubCode = 409, Message = "Product already exists" };
            }
            catch (Exception)
            {
                result = new Result() { Status = false, SubCode = 500, Message = "Internal Server Error" };
            }
            return result;
        }

        public async Task<Result> UpdateAsync(GroceryProduct product)
        {
            Result result = null;
            try
            {
                _context.GroceryProducts.Update(product);
                await _context.SaveChangesAsync();
                result = new Result() { Status = true, SubCode = 200, Message = "Successful" };
            }
            catch (Exception)
            {
                result = new Result() { Status = false, SubCode = 500, Message = "Internal Server Error" };
            }
            return result;
        }

        public async Task<Result> DeleteAsync(int id)
        {

            Result result = null;
            try
            {
                await _context.GroceryProducts.Where(x => x.ProductId == id).ExecuteDeleteAsync();
                await _context.SaveChangesAsync();
                result = new Result() { Status = true, SubCode = 200, Message = "Successful" };
            }
            catch (Exception)
            {
                result = new Result() { Status = false, SubCode = 500, Message = "Internal Server Error" };
            }
            return result;
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
