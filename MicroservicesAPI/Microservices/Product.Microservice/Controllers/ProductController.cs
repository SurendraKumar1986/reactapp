using Product.Microservice.Data;
using Product.Microservice.Entities;
using Product.Microservice.Repositories.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Product.Microservice.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        public IProductRepository _repository;

        public ProductController(IProductRepository repository)
        {
            _repository = repository;
        }

        [HttpGet("GetAllProducts")]
        public async Task<IActionResult> GetAllAsync()
        {
            Result result = null;
            try
            {
                result = await _repository.GetAllAsync(); 
            }
            catch (Exception)
            {
                result = new Result() { Status = false, SubCode = 500, Message = "Internal Server Error" };
            }
            return Ok(result);
        }

        [HttpGet("GetProductById")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            Result result = null;
            try
            {
                result = await _repository.GetByIdAsync(id);
            }
            catch (Exception)
            {
                result = new Result() { Status = false, SubCode = 500, Message = "Internal Server Error" };
            }
            return Ok(result);
        }
        [HttpPost("AddProduct")]
        public async Task<IActionResult> Add(GroceryProduct product)
        {
            Result result = null;
            try
            {
                result = await _repository.AddAsync(product);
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
        [HttpPut("UpdateProduct")]
        public async Task<IActionResult> Update(GroceryProduct product)
        {
            try
            {
                Result result = null;
                result = await _repository.GetByIdAsync(product.ProductId);
                if (result.Results == null) return NotFound();
                else
                {
                    //result.Results.ProductName = product.ProductName;
                    result.Results.Description = product.Description;
                    result.Results.Price = product.Price;
                    result.Results.Quantity = product.Quantity;
                    result.Results.CreatedDate = DateTime.Now;
                    await _repository.UpdateAsync(result.Results);
                    return Ok(result);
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
        [HttpDelete("RemoveProduct")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                Result result = null;
                result = await _repository.GetByIdAsync(id);
                if (result.Results == null)
                    return NotFound();
                else
                    await _repository.DeleteAsync(result.Results.ProductId);

                return Ok(result);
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

    }
}
