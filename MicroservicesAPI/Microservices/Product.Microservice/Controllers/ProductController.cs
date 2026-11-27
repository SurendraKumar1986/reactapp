using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Products.Microservice.Data;
using Products.Microservice.Entities;
using Products.Microservice.Repositories.Interface;

namespace Products.Microservice.Controllers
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
        public async Task<IActionResult> Add(Product product)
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
        public async Task<IActionResult> Update(Product product)
        {
            try
            {
                Result result = null;
                result = await _repository.GetByIdAsync(product.ProductId);
                if (result.Results == null) return NotFound();
                else
                {
                    result.Results.ProductName = product.ProductName;
                    result.Results.Description = product.Description;
                    result.Results.SKU = product.SKU;
                    result.Results.Barcode = product.Barcode;
                    result.Results.BasePrice = product.BasePrice;
                    result.Results.TaxPercentage = product.TaxPercentage;
                    result.Results.Weight = product.Weight;
                    result.Results.Status = product.Status;
                    result.Results.CreatedDate = DateTime.Now;
                    result.Results.ModifiedDate = DateTime.Now;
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
