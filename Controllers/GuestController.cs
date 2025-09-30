using HotelWebApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace HotelWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GuestController : ControllerBase
    {
        private readonly GuestDbContext db;

        public GuestController(GuestDbContext context)
        {
            this.db = context;
        }

        [HttpGet]
        [Route("GetGuestList")]
        public async Task<IActionResult> GetGuestList()
        {
            var guest = await db.Guests.ToListAsync();
            return Ok(guest);
        }
        [HttpGet]
        [Route("GetGuestById")]
        public async Task<IActionResult> GetGuestById(int id)
        {
            var guest = await db.Guests.FindAsync(id);
            if (guest == null)
            {
                return NotFound();
            }
            return Ok(guest);
        }
        [HttpPost]
        [Route("CreateGuest")]
        public async Task<IActionResult> CreateGuest(Guest obj)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            try
            {
                await db.Guests.AddAsync(obj);
                await db.SaveChangesAsync();

                return Ok(obj);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine("DbUpdateException Message: " + ex.Message);
                Console.WriteLine("Inner Exception: " + ex.InnerException?.Message);
                return StatusCode(500, "Database error occurred. Check console for details.");
            }
        }
        [HttpPut]
        [Route("EditGuest")]
        public async Task<IActionResult> EditGuest(int id, Guest obj)
        {
            if (id != obj.GuestId)
            {
                return BadRequest();
            }
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            try
            {
                db.Entry(obj).State = EntityState.Modified;
                await db.SaveChangesAsync();

                return Ok(obj);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine("DbUpdateException Message: " + ex.Message);
                Console.WriteLine("Inner Exception: " + ex.InnerException?.Message);
                return StatusCode(500, "Database error occurred. Check console for details.");
            }
        }
        [HttpDelete]
        [Route("DeleteGuest")]
        public async Task<IActionResult> DeleteGuest(int id)
        {
            var guest = await db.Guests.FindAsync(id);
            if (guest == null)
            {
                return NotFound();
            }
            try
            {
                db.Guests.Remove(guest);
                await db.SaveChangesAsync();
                return Ok();
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine("DbUpdateException Message: " + ex.Message);
                Console.WriteLine("Inner Exception: " + ex.InnerException?.Message);
                return StatusCode(500, "Database error occurred. Check console for details.");
            }
        }
    }
}