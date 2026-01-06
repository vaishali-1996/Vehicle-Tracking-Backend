using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VTS.WebAPI.Data;
using VTS.WebAPI.Models;

namespace VTS.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly VtsDbContext _context;

        public UserController(VtsDbContext context)
        {
            _context = context;
        }

        // 1️⃣ Create User
        [HttpPost]
        public async Task<IActionResult> CreateUser(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return Ok(user);
        }

        // 2️⃣ Update User
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, User user)
        {
            if (id != user.UserID)
                return BadRequest();

            _context.Entry(user).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok(user);
        }

        // 3️⃣ Get All Users
        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            return Ok(await _context.Users.ToListAsync());
        }
    }
}
