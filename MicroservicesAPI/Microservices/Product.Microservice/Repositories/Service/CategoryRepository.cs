using System.Data;
using System.Threading.Tasks;
using Product.Microservice.Data;
using Product.Microservice.Entities;
using Product.Microservice.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Product.Microservice.Repositories.Service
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
                var category = await _context.GroceryCategories.ToListAsync();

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

        public async Task<Result> GetByIdAsync(int Id)
        {
            Result result = null;
            try
            {
                var _categoryById = await _context.GroceryCategories.Where(x => x.CategoryId == Id).FirstOrDefaultAsync();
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

        public async Task<Result> AddAsync(GroceryCategory category)
        {
            Result result = null;
            try
            {
                bool isExist = await _context.GroceryCategories.AnyAsync(x => x.CategoryName == category.CategoryName);
                if (!isExist)
                {
                    await _context.GroceryCategories.AddAsync(category);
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

        public async Task<Result> UpdateAsync(GroceryCategory category)
        {
            Result result = null;
            try
            {
                _context.GroceryCategories.Update(category);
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
                await _context.GroceryCategories.Where(x => x.CategoryId == id).ExecuteDeleteAsync();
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
