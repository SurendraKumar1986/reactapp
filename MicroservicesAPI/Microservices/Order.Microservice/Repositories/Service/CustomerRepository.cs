using System.Data;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Order.Microservice.Entities;
using Order.Microservice.MongoDatabaseSetting;
using Order.Microservice.Repositories.Interface;


namespace Order.Microservice.Repositories.Service
{
    public class OrderRepository : IOrderRepository
    {
        private readonly IMongoCollection<OrderModel> _orders;
        public OrderRepository(IOptions<MongoDbSettings> Setting)
        {
            var client = new MongoClient(Setting.Value.ConnectionString);
            var database = client.GetDatabase(Setting.Value.DatabaseName);
            _orders = database.GetCollection<OrderModel>("Orders");
        }

        public async Task<Result> GetAllAsync()
        {
            Result result = null;
            try
            {
                var orders = await _orders.Find(_ => true).ToListAsync();
                result = new Result() { Results = orders };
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
        public async Task<Result> GetByIdAsync(string id)
        {
            Result result = null;
            try
            {
                var _orderById = await _orders.Find(o => o.OrderId == id).FirstOrDefaultAsync();
                result = new Result() { Results = _orderById };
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
        public async Task<Result> AddAsync(OrderModel order)
        {
            Result result = null;
            try
            {
                var isExist = await _orders.Find(x => x.OrderId == order.OrderId).FirstOrDefaultAsync();
                if (isExist == null)
                {
                    await _orders.InsertOneAsync(order);
                    result = new Result() { Status = true, SubCode = 200, Message = "Successful" };
                }
                else
                {
                    result = new Result() { Status = false, SubCode = 409, Message = "order already exists" };

                }
            }
            catch (Exception)
            {
                result = new Result() { Status = false, SubCode = 500, Message = "Internal Server Error" };
            }
            return result;

        }
        public async Task<Result> UpdateAsync(OrderModel order)
        {
            Result result = null;
            try
            {
                await _orders.ReplaceOneAsync(o => o.OrderId == order.OrderId, order);
                result = new Result() { Status = true, SubCode = 200, Message = "Successful" };
            }
            catch (Exception)
            {
                result = new Result() { Status = false, SubCode = 500, Message = "Internal Server Error" };
            }
            return result;
        }
        public async Task<Result> DeleteAsync(string id)
        {

            Result result = null;
            try
            {
                await _orders.DeleteOneAsync(o => o.OrderId == id);
                result = new Result() { Status = true, SubCode = 200, Message = "Successful" };
            }
            catch (Exception)
            {
                result = new Result() { Status = false, SubCode = 500, Message = "Internal Server Error" };
            }
            return result;
        }
    }
}
