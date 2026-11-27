using Products.Microservice.Data;
using Products.Microservice.Entities;
using Products.Microservice.Repositories.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Products.Microservice.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        public ICategoryRepository _categoryrepository;

        public CategoryController(ICategoryRepository categoryrepository)
        {
            _categoryrepository = categoryrepository;
        }

        [HttpGet("GetAllCategories")]
        public async Task<IActionResult> GetAllAsync()
        {
            Result result = null;
            try
            {
                result = await _categoryrepository.GetAllAsync();
            }
            catch (Exception)
            {
                result = new Result() { Status = false, SubCode = 500, Message = "Internal Server Error" };
            }
            return Ok(result);
        }

        [HttpGet("GetCategoryById")]
        public async Task<IActionResult> GetByIdAsync(int CategoryId)
        {
            Result result = null;
            try
            {
                result = await _categoryrepository.GetByIdAsync(CategoryId);
            }
            catch (Exception)
            {
                result = new Result() { Status = false, SubCode = 500, Message = "Internal Server Error" };
            }
            return Ok(result);
        }
        [HttpPost("AddCategory")]
        public async Task<IActionResult> Add(Category category)
        {
            Result result = null;
            try
            {
                result = await _categoryrepository.AddAsync(category);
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
        public async Task<IActionResult> Update(Category category)
        {
            try
            {
                Result result = null;
                result = await _categoryrepository.GetByIdAsync(category.CategoryId);

                if (result.Results == null) return NotFound();
                else
                {
                    result.Results.CategoryName = category.CategoryName;
                    await _categoryrepository.UpdateAsync(result.Results);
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
        public async Task<IActionResult> Delete(int CategoryId)
        {
            try
            {
                Result result = null;
                result = await _categoryrepository.GetByIdAsync(CategoryId);
                if (result.Results == null)
                    return NotFound();
                else
                    await _categoryrepository.DeleteAsync(result.Results.CategoryId);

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
