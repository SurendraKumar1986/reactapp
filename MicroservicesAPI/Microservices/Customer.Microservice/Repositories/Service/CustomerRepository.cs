using System.Data;
using System.Threading.Tasks;
using Customer.Microservice.Data;
using Customer.Microservice.Entities;
using Customer.Microservice.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Customer.Microservice.Repositories.Service
{
    public class CustomerRepository : ICustomerRepository
    {
        public AppCustomerContext _context { get; }

        public CustomerRepository(AppCustomerContext context)
        {
            _context = context;
        }

        public async Task<Result> GetAllAsync()
        {
            Result result = null;
            try
            {
                var category = await _context.Customers.ToListAsync();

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
                var _customerById = await _context.Customers.Where(x => x.CustomerId == Id).FirstOrDefaultAsync();
                result = new Result() { Results = _customerById };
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

        public async Task<Result> AddAsync(CustomerModel customer)
        {
            Result result = null;
            try
            {
                bool isExist = await _context.Customers.AnyAsync(x => x.CustomerName == customer.CustomerName);
                if (!isExist)
                {
                    await _context.Customers.AddAsync(customer);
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

        public async Task<Result> UpdateAsync(CustomerModel customer)
        {
            Result result = null;
            try
            {
                _context.Customers.Update(customer);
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
                await _context.Customers.Where(x => x.CustomerId == id).ExecuteDeleteAsync();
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
