using Hospital.API.Data;
using Hospital.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Hospital.API.Services;
using System.Security.Claims;
using System.Threading.Tasks;
using System;
using System.Linq;

namespace Hospital.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AppointmentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IEmailService _emailService;

        public AppointmentsController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager,
            IEmailService emailService)
        {
            _context = context;
            _userManager = userManager;
            _emailService = emailService;
        }

        // GET: api/Appointments
        [HttpGet]
        public async Task<IActionResult> GetMyAppointments()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var patient = await _context.Patients.FirstOrDefaultAsync(p => p.UserId == userId);
            var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.UserId == userId);

            if (patient != null)
            {
                var appointments = await _context.Appointments
                    .Where(a => a.PatientId == patient.Id)
                    .ToListAsync();

                return Ok(appointments);
            }
            else if (doctor != null)
            {
                var appointments = await _context.Appointments
                    .Where(a => a.DoctorId == doctor.Id)
                    .ToListAsync();

                return Ok(appointments);
            }

            return Forbid("User is neither a patient nor a doctor.");
        }

        // POST: api/Appointments
        [HttpPost]
        [Authorize(Roles = "Patient")]
        public async Task<IActionResult> CreateAppointment([FromBody] Appointment appointment)
        {
            if (appointment.Date <= DateTime.Now.AddMinutes(1))
                return BadRequest("Invalid date.");

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var patient = await _context.Patients
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.UserId == userId);

            if (patient == null)
                return Forbid("Patient not found in database.");

            // Check for scheduling conflicts
            var conflict = await _context.Appointments.AnyAsync(a =>
                a.DoctorId == appointment.DoctorId &&
                a.Date == appointment.Date &&
                a.Status != "Cancelled");

            if (conflict)
                return BadRequest("There is already an appointment scheduled with this doctor at this time.");

            appointment.PatientId = patient.Id;
            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            // Send email notifications
            var doctor = await _context.Doctors
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.Id == appointment.DoctorId);

            if (doctor?.User?.Email != null && patient?.User?.Email != null)
            {
                await _emailService.SendEmailAsync(
                    patient.User.Email,
                    "Appointment Confirmation",
                    $"Hello {patient.FullName},\n\nYour appointment with Dr. {doctor.FullName} is scheduled for {appointment.Date:dd/MM/yyyy HH:mm}.\n\nStatus: {appointment.Status}."
                );

                await _emailService.SendEmailAsync(
                    doctor.User.Email,
                    "New Appointment Scheduled",
                    $"Hello Dr. {doctor.FullName},\n\nA new appointment with patient {patient.FullName} has been scheduled for {appointment.Date:dd/MM/yyyy HH:mm}."
                );
            }

            return CreatedAtAction(nameof(GetMyAppointments), new { id = appointment.Id }, appointment);
        }

        // DELETE: api/Appointments/cancel/{appointmentId}
        [HttpDelete("cancel/{appointmentId}")]
        [Authorize(Roles = "Patient")]
        public async Task<IActionResult> CancelAppointment(int appointmentId)
        {
            var appointment = await _context.Appointments.FindAsync(appointmentId);

            if (appointment == null)
                return NotFound(new { message = "Appointment not found." });

            if (appointment.Status == "Cancelled")
                return BadRequest(new { message = "This appointment has already been cancelled." });

            var hoursUntilAppointment = (appointment.Date - DateTime.Now).TotalHours;

            if (hoursUntilAppointment < 48)
            {
                return BadRequest(new
                {
                    message = "Cancellation not allowed. You can only cancel appointments at least 48 hours in advance."
                });
            }

            appointment.Status = "Cancelled";
            await _context.SaveChangesAsync();

            return Ok(new { message = "Appointment successfully cancelled." });
        }

        // GET: api/Appointments/upcoming
        [HttpGet("upcoming")]
        public async Task<IActionResult> GetUpcomingAppointments()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var patient = await _context.Patients.FirstOrDefaultAsync(p => p.UserId == userId);
            var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.UserId == userId);
            var now = DateTime.Now;

            if (patient != null)
            {
                var appointments = await _context.Appointments
                    .Where(a => a.PatientId == patient.Id && a.Date > now && a.Status != "Cancelled")
                    .Include(a => a.Doctor)
                    .ToListAsync();

                return Ok(appointments);
            }
            else if (doctor != null)
            {
                var appointments = await _context.Appointments
                    .Where(a => a.DoctorId == doctor.Id && a.Date > now && a.Status != "Cancelled")
                    .Include(a => a.Patient)
                    .ToListAsync();

                return Ok(appointments);
            }

            return Forbid("User is neither a patient nor a doctor.");
        }

        // PUT: api/Appointments/update-status/{appointmentId}
        [HttpPut("update-status/{appointmentId}")]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> UpdateStatus(int appointmentId, [FromBody] string newStatus)
        {
            var appointment = await _context.Appointments.FindAsync(appointmentId);
            if (appointment == null)
                return NotFound("Appointment not found.");

            var validStatuses = new[] { "Pending", "Accepted", "Refused" };
            if (!validStatuses.Contains(newStatus))
                return BadRequest("Invalid status.");

            var doctorEmail = User.Identity?.Name;

            var doctor = await _context.Doctors
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.User.Email == doctorEmail);

            if (doctor == null || appointment.DoctorId != doctor.Id)
                return Forbid("You are not authorized to update this appointment.");

            appointment.Status = newStatus;
            await _context.SaveChangesAsync();

            return Ok("Appointment status updated.");
        }

        // GET: api/Appointments/all
        [HttpGet("all")]
        [Authorize(Roles = "Admin,Doctor")]
        public async Task<IActionResult> GetAllAppointments()
        {
            var appointments = await _context.Appointments
                .Include(a => a.Doctor).ThenInclude(d => d!.User)
                .Include(a => a.Patient).ThenInclude(p => p!.User)
                .ToListAsync();

            var result = appointments.Select(a => new
            {
                a.Id,
                DoctorName = a.Doctor?.FullName ?? string.Empty,
                PatientName = a.Patient?.FullName ?? string.Empty,
                a.Date,
                a.Status
            });

            return Ok(result);
        }
    }
}
