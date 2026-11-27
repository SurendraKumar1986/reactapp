using AuthServices.Data;
using AuthServices.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace AuthServices.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthDbContext _dbContext;
        private readonly IJwtAuthManager _jwtAuthManager;

        public AuthController(AuthDbContext dbContext, IJwtAuthManager jwtAuthManager)
        {
            _dbContext = dbContext;
            _jwtAuthManager = jwtAuthManager;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] Users user)
        {
            if (string.IsNullOrWhiteSpace(user.UserName) || string.IsNullOrWhiteSpace(user.Password))
                return BadRequest("Username and password are required.");

            var exists = await _dbContext.Users.AnyAsync(u => u.UserName == user.UserName || u.Email == user.Email);
            if (exists)
                return Conflict("User already exists.");

            // Hash the password before storing
            var hasher = new PasswordHasher<Users>();
            user.Password = hasher.HashPassword(user, user.Password);

            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();

            // Do not return the password hash in the response
            user.Password = null;

            return CreatedAtAction(nameof(Register), new { id = user.UserId }, user);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] AuthRequest request)
        {
            // Lookup by username only, then verify the hashed password
            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.UserName == request.UserName);
            if (user == null)
                return Unauthorized("Invalid credentials");

            var hasher = new PasswordHasher<Users>();
            var verifyResult = hasher.VerifyHashedPassword(user, user.Password, request.Password);
            if (verifyResult == PasswordVerificationResult.Failed)
                return Unauthorized("Invalid credentials");

            var token = _jwtAuthManager.GenerateToken(user);

            return Ok(new AuthResponse { Token = token, ExpiresAt = DateTime.UtcNow.AddHours(6) });
        }
    }
}
