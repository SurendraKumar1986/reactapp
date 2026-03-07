using Customer.Microservice.Data;
using Customer.Microservice.Entities;
using Customer.Microservice.Repositories.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Customer.Microservice.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        public ICustomerRepository _customerrepository;

        public CustomerController(ICustomerRepository customerrepository)
        {
            _customerrepository = customerrepository;
        }

        [HttpGet("GetAllCustomers")]
        public async Task<IActionResult> GetAllAsync()
        {
            try
            {
                var result = await _customerrepository.GetAllAsync();
                return Ok(result);
            }
            catch
            {
                return StatusCode(500, new Result
                {
                    Status = false,
                    SubCode = 500,
                    Message = "Internal Server Error"
                });
            }
        }

        [HttpGet("GetCustomerById")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            Result result = null;
            try
            {
                result = await _customerrepository.GetByIdAsync(id);
            }
            catch (Exception)
            {
                result = new Result() { Status = false, SubCode = 500, Message = "Internal Server Error" };
            }
            return Ok(result);
        }
        [HttpPost("AddCustomer")]
        public async Task<IActionResult> Add(CustomerModel customer)
        {
            Result result = null;
            try
            {
                Result result = await _customerrepository.AddAsync(customer);
                if (result.Status)
                    return Ok(result);
                else
                    return StatusCode(result.SubCode, result);
            }
            catch (Exception)
            {
                return StatusCode(500, new Result
                {
                    Status = false,
                    SubCode = 500,
                    Message = "Unexpected error occurred"
                });
            }

        }
        [HttpPut("UpdateCustomer")]
        public async Task<IActionResult> Update(CustomerModel customer)
        {
            try
            {
                Result result = null;
                result = await _customerrepository.GetByIdAsync(customer.CustomerId);

                if (result.Results == null) return NotFound();
                else
                {
                    result.Results.CustomerName = customer.CustomerName;
                    result.Results.Address = customer.Address;
                    result.Results.MobileNumber = customer.MobileNumber;
                    result.Results.Email = customer.Email;
                    result.Results.PinCode = customer.PinCode;
                    await _customerrepository.UpdateAsync(result.Results);
                    return Ok(new { Message = "Customer updated successfully" });
                }
            }
            catch (Exception)
            {
                return StatusCode(500, new Result
                {
                    Status = false,
                    SubCode = 500,
                    Message = "Unexpected error occurred"
                });
            }
        }
        [HttpDelete("RemoveCustomer")]
        public async Task<IActionResult> Delete(int id)
        {
            var _category = await _customerrepository.GetByIdAsync(id);
            if (_category == null) return NotFound();
            await _customerrepository.DeleteAsync(id);
            return Ok(new { Message = "Customer removed successfully" });
        }

    }
}
