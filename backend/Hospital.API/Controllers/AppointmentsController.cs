using Hospital.API.Data;
using Hospital.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using Hospital.API.Services;
using System.Security.Claims;
using System.Threading.Tasks;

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

        // GET: api/appointments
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

            return Forbid("Usuário não é paciente nem médico.");
        }

        // POST: api/appointments
        [HttpPost]
        [Authorize(Roles = "Patient")]
        public async Task<IActionResult> CreateAppointment([FromBody] Appointment appointment)
        {
            if (appointment.Date <= DateTime.Now.AddMinutes(1))
                return BadRequest("Data inválida.");

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var patient = await _context.Patients
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.UserId == userId);

            if (patient == null)
                return Forbid("Paciente não encontrado no banco de dados.");

            // Verifica conflito
            var conflict = await _context.Appointments.AnyAsync(a =>
                a.DoctorId == appointment.DoctorId &&
                a.Date == appointment.Date &&
                a.Status != "Cancelled");

            if (conflict)
                return BadRequest("Já existe uma consulta agendada com este médico neste horário.");

            appointment.PatientId = patient.Id;
            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            // Envio de e-mails
            var doctor = await _context.Doctors
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.Id == appointment.DoctorId);

            if (doctor?.User?.Email != null && patient?.User?.Email != null)
            {
                await _emailService.SendEmailAsync(
                    patient.User.Email,
                    "Confirmação de Agendamento",
                    $"Olá {patient.FullName},\n\nSua consulta com Dr(a). {doctor.FullName} foi agendada para {appointment.Date:dd/MM/yyyy HH:mm}.\n\nStatus: {appointment.Status}."
                );

                await _emailService.SendEmailAsync(
                    doctor.User.Email,
                    "Nova Consulta Agendada",
                    $"Olá Dr(a). {doctor.FullName},\n\nUma nova consulta foi agendada com o paciente {patient.FullName} para {appointment.Date:dd/MM/yyyy HH:mm}."
                );
            }

            return CreatedAtAction(nameof(GetMyAppointments), new { id = appointment.Id }, appointment);
        }

        [HttpDelete("cancel/{appointmentId}")]
        [Authorize(Roles = "Patient")]
        public async Task<IActionResult> CancelAppointment(int appointmentId, [FromServices] ApplicationDbContext context)
        {
            var appointment = await context.Appointments.FindAsync(appointmentId);

            if (appointment == null)
                return NotFound(new { message = "Consulta não encontrada." });

            if (appointment.Status == "Cancelled")
                return BadRequest(new { message = "Essa consulta já foi cancelada." });

            var hoursUntilAppointment = (appointment.Date - DateTime.Now).TotalHours;

            if (hoursUntilAppointment < 48)
            {
                return BadRequest(new
                {
                    message = "Cancelamento não permitido. Só é possível cancelar consultas com mais de 48 horas de antecedência."
                });
            }


            appointment.Status = "Cancelled";
            await context.SaveChangesAsync();

            return Ok(new { message = "Consulta cancelada com sucesso." });
        }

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
                    .ToListAsync();

                return Ok(appointments);
            }
            else if (doctor != null)
            {
                var appointments = await _context.Appointments
                    .Where(a => a.DoctorId == doctor.Id && a.Date > now && a.Status != "Cancelled")
                    .ToListAsync();

                return Ok(appointments);
            }

            return Forbid("Usuário não é paciente nem médico.");
        }



    }
}
