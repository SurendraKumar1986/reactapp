using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Order.Microservice.Entities;
using Order.Microservice.Repositories.Interface;

namespace Order.Microservice.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        public OrderController(IOrderRepository order)
        {
            _order = order;
        }

        public IOrderRepository _order { get; }

        [HttpGet("GetAllOrders")]
        public async Task<IActionResult> GetAllAsync()
        {
            Result result = null;
            try
            {
                result = await _order.GetAllAsync();
            }
            catch (Exception)
            {
                result = new Result() { Status = false, SubCode = 500, Message = "Internal Server Error" };
            }
            return Ok(result);
        }
        [HttpGet("GetOrderById")]
        public async Task<IActionResult> GetByIdAsync(string id)
        {
            Result result = null;
            try
            {
                result = await _order.GetByIdAsync(id);

            }
            catch (Exception)
            {
                result = new Result() { Status = false, SubCode = 500, Message = "Internal Server Error" };
            }
            return Ok(result);
        }
        [HttpPost("AddOrder")]
        public async Task<IActionResult> AddAsync(OrderModel order)
        {
            Result result = null;
            try
            {
                result = await _order.AddAsync(order);
            }
            catch (Exception)
            {
                result = new Result() { Status = false, SubCode = 500, Message = "Internal Server Error" };
            }
            return Ok(result);
        }
        [HttpPut("UpdateOrder")]
        public async Task<IActionResult> UpdateAsync(OrderModel order)
        {
            Result result = null;
            try
            {
                result = await _order.UpdateAsync(order);
            }
            catch (Exception)
            {
                result = new Result() { Status = false, SubCode = 500, Message = "Internal Server Error" };
            }
            return Ok(result);
        }
        [HttpDelete("DeleteOrder")]
        public async Task<IActionResult> DeleteAsync(string id)
        {
            Result result = null;
            try
            {
                result = await _order.DeleteAsync(id);
            }
            catch (Exception)
            {
                result = new Result() { Status = false, SubCode = 500, Message = "Internal Server Error" };
            }
            return Ok(result);
        }
    }
}
