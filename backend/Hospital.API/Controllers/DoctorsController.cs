using Hospital.API.Data;
using Hospital.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Hospital.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Patient,Doctor")]
    public class DoctorsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DoctorsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Doctors
        [HttpGet]
        public async Task<IActionResult> GetAllDoctors()
        {
            var doctors = await _context.Doctors
                .Include(d => d.User)
                .ToListAsync();

            var result = doctors.Select(d => new
            {
                d.Id,
                d.FullName,
                d.Specialty,
                Email = d.User?.Email ?? ""
            });

            return Ok(result);
        }

        // DELETE: api/Doctors/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteDoctor(int id)
        {
            var doctor = await _context.Doctors
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (doctor == null)
                return NotFound(new { message = "Doctor not found" });

            if (doctor.User != null)
                _context.Users.Remove(doctor.User);

            _context.Doctors.Remove(doctor);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Doctor deleted successfully" });
        }

        // PUT: api/Doctors/{id}
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateDoctor(int id, [FromBody] Doctor updatedDoctor)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var doctor = await _context.Doctors
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (doctor == null)
                return NotFound(new { message = "Doctor not found" });

            doctor.FullName = updatedDoctor.FullName;
            doctor.Specialty = updatedDoctor.Specialty;

            if (doctor.User != null && !string.IsNullOrWhiteSpace(updatedDoctor.User?.Email))
            {
                var newEmail = updatedDoctor.User.Email;
                doctor.User.Email = newEmail;
                doctor.User.UserName = newEmail;
                doctor.User.NormalizedEmail = newEmail.ToUpperInvariant();
                doctor.User.NormalizedUserName = newEmail.ToUpperInvariant();
            }

            await _context.SaveChangesAsync();

            return Ok(new { message = "Doctor updated successfully" });
        }
    }
}
