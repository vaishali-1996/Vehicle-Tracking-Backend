using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VTS.WebAPI.Data;
using VTS.WebAPI.Models;

namespace VTS.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VehicleController : ControllerBase
    {
        private readonly VtsDbContext _context;

        public VehicleController(VtsDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllVehicles()
        {
            var vehicles = await _context.Vehicles.ToListAsync();
            return Ok(vehicles);
        }

        // 1️⃣ Create Vehicle
        [HttpPost]
        public async Task<IActionResult> CreateVehicle(Vehicle vehicle)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _context.Vehicles.Add(vehicle);
            await _context.SaveChangesAsync();
            return Ok(vehicle);
        }

        // 2️⃣ Update Vehicle
        [HttpPut("{vehicleID}")]
        public async Task<IActionResult> UpdateVehicle(int vehicleID, Vehicle vehicle)
        {
            if (vehicleID != vehicle.VehicleID)
                return BadRequest();

            _context.Entry(vehicle).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok(vehicle);
        }

        // 3️⃣ Get Vehicles by User
        [HttpGet("by-user/{userId}")]
        public async Task<IActionResult> GetVehiclesByUser(int userId)
        {
            return Ok(await _context.Vehicles
                .Where(v => v.UserID == userId)
                .ToListAsync());
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchVehicles(
            string searchText = "",
            int pageNumber = 1,
            int pageSize = 10)
        {
            var query = _context.Vehicles
                .Where(v =>
                    v.VehicleNumber.Contains(searchText) ||
                    v.VehicleType.Contains(searchText) ||
                    v.MakeOfVehicle.Contains(searchText));

            var totalCount = await query.CountAsync();

            var vehicles = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(new
            {
                totalCount,
                pageNumber,
                pageSize,
                vehicles
            });
        }

    }
}
