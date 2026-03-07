using Product.Microservice.Data;
using Product.Microservice.Entities;
using Product.Microservice.Repositories.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Product.Microservice.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        public ICategoryRepository _groceryrepository;

        public CategoryController(ICategoryRepository groceryrepository)
        {
            _groceryrepository = groceryrepository;
        }

        [HttpGet("GetAllCategories")]
        public async Task<IActionResult> GetAllAsync()
        {
            Result result = null;
            try
            {
                result = await _groceryrepository.GetAllAsync();
            }
            catch (Exception)
            {
                result = new Result() { Status = false, SubCode = 500, Message = "Internal Server Error" };
            }
            return Ok(result);
        }

        [HttpGet("GetCategoryById")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            Result result = null;
            try
            {
                result = await _groceryrepository.GetByIdAsync(id);
            }
            catch (Exception)
            {
                result = new Result() { Status = false, SubCode = 500, Message = "Internal Server Error" };
            }
            return Ok(result);
        }
        [HttpPost("AddCategory")]
        public async Task<IActionResult> Add(GroceryCategory category)
        {
            Result result = null;
            try
            {
                result = await _groceryrepository.AddAsync(category);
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
        [HttpPut("UpdateCategory")]
        public async Task<IActionResult> Update(GroceryCategory category)
        {
            try
            {
                Result result = null;
                result = await _groceryrepository.GetByIdAsync(category.CategoryId);

                if (result.Results == null) return NotFound();
                else
                {
                    result.Results.CategoryName = category.CategoryName;
                    await _groceryrepository.UpdateAsync(result.Results);
                    return Ok(new { Message = "Category updated successfully" });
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
        [HttpDelete("RemoveCategory")]
        public async Task<IActionResult> Delete(int id)
        {
            var _category = await _groceryrepository.GetByIdAsync(id);
            if (_category == null) return NotFound();
            _groceryrepository.DeleteAsync(id);
            await _groceryrepository.SaveAsync();
            return Ok(new { Message = "Category removed successfully" });
        }

    }
}
