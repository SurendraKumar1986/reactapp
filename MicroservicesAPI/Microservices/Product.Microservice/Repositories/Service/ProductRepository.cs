using System.Threading.Tasks;
using Products.Microservice.Data;
using Products.Microservice.Entities;
using Products.Microservice.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Products.Microservice.Repositories.Service
{
    public class ProductRepository : IProductRepository
    {
        public AppProductContext _context { get; }

        public ProductRepository(AppProductContext context)
        {
            _context = context;
        }

        public async Task<Result> GetAllAsync()
        {
            Result result = null;
            try
            {
                var _product = await _context.Products.ToListAsync();

                result = new Result() { Results = _product };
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

        public async Task<Result?> GetByIdAsync(int ProductId)
        {
            Result result = null;
            try
            {
                var _product = await _context.Products.Where(x => x.ProductId == ProductId).FirstOrDefaultAsync();
                result = new Result() { Results = _product };
            }
            catch (Exception)
            {
                result = new Result() { Status = false, SubCode = 500, Message = "Internal Server Error" };
            }
            return result;
        }

        public async Task<Result> AddAsync(Product product)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // Check duplicate product
                bool isExists = await _context.Products
                    .AnyAsync(x => x.ProductName == product.ProductName);

                if (isExists)
                {
                    return new Result
                    {
                        Status = false,
                        SubCode = 409,
                        Message = "Product already exists"
                    };
                }

                // Preserve child collections, then detach them from the product so EF won't insert them with the parent
                var images = product.ProductImages?.ToList();
                var variants = product.ProductVariants?.ToList();

                product.ProductImages = null;
                product.ProductVariants = null;

                // Insert only the product to get the generated ProductId
                await _context.Products.AddAsync(product);
                await _context.SaveChangesAsync();

                int productId = product.ProductId;

                // Insert images explicitly with ProductId set
                if (images?.Any() == true)
                {
                    foreach (var image in images)
                    {
                        image.ImageId = 0; // ensure DB generates identity
                        image.ProductId = productId;
                    }

                    await _context.ProductImages.AddRangeAsync(images);
                }

                // Insert variants explicitly with ProductId set
                if (variants?.Any() == true)
                {
                    foreach (var variant in variants)
                    {
                        variant.VariantId = 0; // ensure DB generates identity
                        variant.ProductId = productId;
                    }

                    await _context.ProductVariants.AddRangeAsync(variants);
                }

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return new Result
                {
                    Status = true,
                    SubCode = 200,
                    Message = "Product added successfully"
                };
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();

                return new Result
                {
                    Status = false,
                    SubCode = 500,
                    Message = "Internal Server Error"
                };
            }
        }
        //public async Task<Result> AddAsync(Product product)
        //{
        //    await using var transaction = await _context.Database.BeginTransactionAsync();

        //    try
        //    {
        //        // Check duplicate product
        //        bool isExists = await _context.Products
        //            .AnyAsync(x => x.ProductName == product.ProductName);

        //        if (isExists)
        //        {
        //            return new Result
        //            {
        //                Status = false,
        //                SubCode = 409,
        //                Message = "Product already exists"
        //            };
        //        }

        //        // Product
        //        await _context.Products.AddAsync(product);
        //        await _context.SaveChangesAsync();


        //        await transaction.CommitAsync();

        //        return new Result
        //        {
        //            Status = true,
        //            SubCode = 200,
        //            Message = "Product added successfully"
        //        };
        //    }
        //    catch (Exception ex)
        //    {
        //        await transaction.RollbackAsync();

        //        return new Result
        //        {
        //            Status = false,
        //            SubCode = 500,
        //            Message = "Internal Server Error"
        //        };
        //    }
        //}
        public async Task<Result> UpdateAsync(Product product)
        {
            Result result = null;
            try
            {
                _context.Products.Update(product);
                await _context.SaveChangesAsync();
                result = new Result() { Status = true, SubCode = 200, Message = "Successful" };
            }
            catch (Exception)
            {
                result = new Result() { Status = false, SubCode = 500, Message = "Internal Server Error" };
            }
            return result;
        }

        public async Task<Result> DeleteAsync(int ProductId)
        {

            Result result = null;
            try
            {
                await _context.Products.Where(x => x.ProductId == ProductId).ExecuteDeleteAsync();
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
