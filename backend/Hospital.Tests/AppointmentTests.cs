using System;
using System.Threading.Tasks;
using Hospital.API.Controllers;
using Hospital.API.Data;
using Hospital.API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using Hospital.Tests.Helpers;
using Xunit;
using Hospital.API.Services;

namespace Hospital.Tests
{
	public class AppointmentTests
	{
		[Fact]
		public async Task CreateAppointment_Should_Return_BadRequest_When_ConflictExists()
		{
			// Arrange
			var options = new DbContextOptionsBuilder<ApplicationDbContext>()
				.UseInMemoryDatabase("HospitalTestDb")
				.Options;

			using var context = new ApplicationDbContext(options);

			var store = new Mock<IUserStore<IdentityUser>>();
			var mockUserManager = new Mock<UserManager<IdentityUser>>(
				store.Object, null!, null!, null!, null!, null!, null!, null!, null!
			);

			var mockEmailService = new Mock<IEmailService>();
			var controller = new AppointmentsController(context, mockUserManager.Object, mockEmailService.Object);
			controller.MockAuthenticatedUser("p1");

			var doctor = new Doctor { Id = 1, FullName = "Dr. Test", Specialty = "Cardiology", UserId = "d1" };
			var patient = new Patient { Id = 1, FullName = "Test Patient", UserId = "p1" };

			context.Doctors.Add(doctor);
			context.Patients.Add(patient);
			context.Appointments.Add(new Appointment
			{
				DoctorId = doctor.Id,
				PatientId = patient.Id,
				Date = new DateTime(2025, 12, 1, 10, 0, 0),
				Status = "Confirmed"
			});
			await context.SaveChangesAsync();

			var newAppointment = new Appointment
			{
				DoctorId = doctor.Id,
				Date = new DateTime(2025, 12, 1, 10, 0, 0)
			};

			// Act
			var result = await controller.CreateAppointment(newAppointment);

			// Assert
			Assert.IsType<BadRequestObjectResult>(result);
		}

		[Fact]
		public async Task CreateAppointment_Should_SendEmails_ToDoctorAndPatient()
		{
			// Arrange
			var options = new DbContextOptionsBuilder<ApplicationDbContext>()
				.UseInMemoryDatabase("HospitalTestEmailDb")
				.Options;

			using var context = new ApplicationDbContext(options);

			var store = new Mock<IUserStore<IdentityUser>>();
			var mockUserManager = new Mock<UserManager<IdentityUser>>(
				store.Object, null!, null!, null!, null!, null!, null!, null!, null!
			);

			var mockEmailService = new Mock<IEmailService>();
			var controller = new AppointmentsController(context, mockUserManager.Object, mockEmailService.Object);
			controller.MockAuthenticatedUser("p1", "Patient");

			// Add users to the context
			var doctorUser = new IdentityUser { Id = "d1", Email = "dr@email.com" };
			var patientUser = new IdentityUser { Id = "p1", Email = "patient@email.com" };
			context.Users.Add(doctorUser);
			context.Users.Add(patientUser);

			// Add doctor and patient with a reference to the user
			var doctor = new Doctor { Id = 1, FullName = "Dr. Email", UserId = "d1", User = doctorUser };
			var patient = new Patient { Id = 1, FullName = "Patient Email", UserId = "p1", User = patientUser };
			context.Doctors.Add(doctor);
			context.Patients.Add(patient);
			await context.SaveChangesAsync();

			var newAppointment = new Appointment
			{
				DoctorId = doctor.Id,
				Date = DateTime.Now.AddDays(2),
				Status = "Confirmed"
			};

			// Act
			var result = await controller.CreateAppointment(newAppointment);

			// Assert
			var created = Assert.IsType<CreatedAtActionResult>(result);

			mockEmailService.Verify(m => m.SendEmailAsync(
				patientUser.Email,
				It.IsAny<string>(),
				It.Is<string>(body => body.Contains("Your appointment"))
			), Times.Once);

			mockEmailService.Verify(m => m.SendEmailAsync(
				doctorUser.Email,
				It.IsAny<string>(),
				It.Is<string>(body => body.Contains("A new appointment"))
			), Times.Once);
		}

	}
}
