using Hospital.API.Data;
using Hospital.API.DTOs;
using Hospital.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Hospital.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PrescriptionsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public PrescriptionsController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // POST: /api/Prescriptions
        [HttpPost]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> CreatePrescription([FromBody] PrescriptionCreateDto dto)
        {
            var userEmail = User.Identity?.Name;

            // Get the logged-in doctor
            var doctor = await _context.Doctors
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.User.Email == userEmail);

            if (doctor == null)
                return Unauthorized("Doctor not found.");

            // Get the matching appointment
            var appointment = await _context.Appointments
                .Include(a => a.Prescription)
                .FirstOrDefaultAsync(a => a.Id == dto.AppointmentId && a.DoctorId == doctor.Id);

            if (appointment == null)
                return NotFound("Appointment not found or does not belong to the doctor.");

            if (appointment.Prescription != null)
                return BadRequest("A prescription already exists for this appointment.");

            // Create the prescription
            var prescription = new Prescription
            {
                AppointmentId = appointment.Id,
                Medication = dto.Medication,
                Dosage = dto.Dosage,
                Instructions = dto.Instructions,
                DateIssued = DateTime.UtcNow
            };

            _context.Prescriptions.Add(prescription);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Prescription created successfully.",
                prescriptionId = prescription.Id
            });
        }

        // GET: /api/Prescriptions/patient/{patientId}
        [HttpGet("patient/{patientId}")]
        [Authorize(Roles = "Patient,Doctor")]
        public async Task<IActionResult> GetPrescriptionsForPatient(int patientId)
        {
            var prescriptions = await _context.Prescriptions
                .Include(p => p.Appointment)
                    .ThenInclude(a => a!.Doctor)
                .Where(p => p.Appointment!.PatientId == patientId)
                .Select(p => new
                {
                    p.Id,
                    p.Medication,
                    p.Dosage,
                    p.Instructions,
                    p.DateIssued,
                    Doctor = p.Appointment!.Doctor!.FullName,
                    AppointmentDate = p.Appointment!.Date
                })
                .ToListAsync();

            return Ok(prescriptions);
        }

        // GET: /api/Prescriptions/appointment/{appointmentId}
        [HttpGet("appointment/{appointmentId}")]
        [Authorize(Roles = "Patient,Doctor")]
        public async Task<IActionResult> GetPrescriptionByAppointment(int appointmentId)
        {
            var prescription = await _context.Prescriptions
                .Include(p => p.Appointment)
                .FirstOrDefaultAsync(p => p.AppointmentId == appointmentId);

            if (prescription == null)
                return NotFound("Prescription not found.");

            return Ok(prescription);
        }

        // GET: /api/Prescriptions
        [HttpGet]
        [Authorize(Roles = "Patient")]
        public async Task<IActionResult> GetMyPrescriptions()
        {
            var userEmail = User.Identity?.Name;

            var patient = await _context.Patients
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.User!.Email == userEmail);

            if (patient == null)
                return Unauthorized("Patient not found.");

            var prescriptions = await _context.Prescriptions
                .Include(p => p.Appointment)
                    .ThenInclude(a => a!.Doctor)
                .Where(p => p.Appointment!.PatientId == patient.Id)
                .Select(p => new
                {
                    p.Id,
                    p.Medication,
                    p.Dosage,
                    p.Instructions,
                    p.DateIssued,
                    Doctor = p.Appointment!.Doctor!.FullName,
                    AppointmentDate = p.Appointment!.Date
                })
                .ToListAsync();

            return Ok(prescriptions);
        }
    }
}
