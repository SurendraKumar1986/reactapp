using System.Data;
using System.Threading.Tasks;
using Products.Microservice.Data;
using Products.Microservice.Entities;
using Products.Microservice.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Products.Microservice.Repositories.Service
{
    public class CategoryRepository : ICategoryRepository
    {
        public AppProductContext _context { get; }

        public CategoryRepository(AppProductContext context)
        {
            _context = context;
        }

        public async Task<Result> GetAllAsync()
        {
            Result result = null;
            try
            {
                var category = await _context.Categories.ToListAsync();

                result = new Result() { Results = category };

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

        public async Task<Result> GetByIdAsync(int CategoryId)
        {
            Result result = null;
            try
            {
                var _categoryById = await _context.Categories.Where(x => x.CategoryId == CategoryId).FirstOrDefaultAsync();
                result = new Result() { Results = _categoryById };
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

        public async Task<Result> AddAsync(Category category)
        {
            Result result = null;
            try
            {
                bool isExist = await _context.Categories.AnyAsync(x => x.CategoryName == category.CategoryName);
                if (!isExist)
                {
                    await _context.Categories.AddAsync(category);
                    await _context.SaveChangesAsync();
                    result = new Result() { Status = true, SubCode = 200, Message = "Successful" };
                }
                else
                {
                    result = new Result() { Status = false, SubCode = 409, Message = "Category already exists" };

                }
            }
            catch (Exception)
            {
                result = new Result() { Status = false, SubCode = 500, Message = "Internal Server Error" };
            }
            return result;

        }

        public async Task<Result> UpdateAsync(Category category)
        {
            Result result = null;
            try
            {
                _context.Categories.Update(category);
                await _context.SaveChangesAsync();
                result = new Result() { Status = true, SubCode = 200, Message = "Successful" };
            }
            catch (Exception)
            {
                result = new Result() { Status = false, SubCode = 500, Message = "Internal Server Error" };
            }
            return result;
        }

        public async Task<Result> DeleteAsync(int CategoryId)
        {

            Result result = null;
            try
            {
                await _context.Categories.Where(x => x.CategoryId == CategoryId).ExecuteDeleteAsync();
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
