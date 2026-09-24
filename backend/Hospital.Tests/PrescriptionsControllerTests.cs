using System;
using System.Linq;
using System.Threading.Tasks;
using Hospital.API.Controllers;
using Hospital.API.Data;
using Hospital.API.DTOs;
using Hospital.API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using Hospital.Tests.Helpers;
using Xunit;

namespace Hospital.Tests
{
    public class PrescriptionsControllerTests
    {
        private static ApplicationDbContext BuildContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(dbName)
                .Options;
            return new ApplicationDbContext(options);
        }

        private static PrescriptionsController BuildController(ApplicationDbContext context)
        {
            var store = new Mock<IUserStore<IdentityUser>>();
            var mockUserManager = new Mock<UserManager<IdentityUser>>(
                store.Object, null!, null!, null!, null!, null!, null!, null!, null!
            );
            return new PrescriptionsController(context, mockUserManager.Object);
        }

        [Fact]
        public async Task CreatePrescription_Should_ReturnUnauthorized_When_DoctorNotFound()
        {
            using var context = BuildContext(nameof(CreatePrescription_Should_ReturnUnauthorized_When_DoctorNotFound));
            var controller = BuildController(context);
            controller.MockAuthenticatedUser("d1", "Doctor", email: "unknown@hospital.com");

            var dto = new PrescriptionCreateDto { AppointmentId = 1, Medication = "Ibuprofen", Dosage = "Once a day", Instructions = "Take with water" };

            var result = await controller.CreatePrescription(dto);

            Assert.IsType<UnauthorizedObjectResult>(result);
        }

        [Fact]
        public async Task CreatePrescription_Should_ReturnNotFound_When_AppointmentDoesNotBelongToDoctor()
        {
            using var context = BuildContext(nameof(CreatePrescription_Should_ReturnNotFound_When_AppointmentDoesNotBelongToDoctor));
            var doctorUser = new IdentityUser { Id = "d1", Email = "dr@hospital.com" };
            context.Users.Add(doctorUser);
            context.Doctors.Add(new Doctor { Id = 1, FullName = "Dr. A", UserId = "d1", User = doctorUser });
            context.Appointments.Add(new Appointment { Id = 1, DoctorId = 2, PatientId = 1, Date = DateTime.Now.AddDays(1), Status = "Confirmed" });
            await context.SaveChangesAsync();

            var controller = BuildController(context);
            controller.MockAuthenticatedUser("d1", "Doctor", email: "dr@hospital.com");

            var dto = new PrescriptionCreateDto { AppointmentId = 1, Medication = "Ibuprofen", Dosage = "Once a day", Instructions = "Take with water" };

            var result = await controller.CreatePrescription(dto);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task CreatePrescription_Should_ReturnBadRequest_When_PrescriptionAlreadyExists()
        {
            using var context = BuildContext(nameof(CreatePrescription_Should_ReturnBadRequest_When_PrescriptionAlreadyExists));
            var doctorUser = new IdentityUser { Id = "d1", Email = "dr@hospital.com" };
            context.Users.Add(doctorUser);
            context.Doctors.Add(new Doctor { Id = 1, FullName = "Dr. A", UserId = "d1", User = doctorUser });
            context.Appointments.Add(new Appointment { Id = 1, DoctorId = 1, PatientId = 1, Date = DateTime.Now.AddDays(1), Status = "Confirmed" });
            await context.SaveChangesAsync();

            context.Prescriptions.Add(new Prescription { AppointmentId = 1, Medication = "Existing", Dosage = "Once a day", Instructions = "-" });
            await context.SaveChangesAsync();

            var controller = BuildController(context);
            controller.MockAuthenticatedUser("d1", "Doctor", email: "dr@hospital.com");

            var dto = new PrescriptionCreateDto { AppointmentId = 1, Medication = "New", Dosage = "Twice a day", Instructions = "Take on an empty stomach" };

            var result = await controller.CreatePrescription(dto);

            Assert.IsType<BadRequestObjectResult>(result);
            Assert.Single(context.Prescriptions);
        }

        [Fact]
        public async Task CreatePrescription_Should_Succeed_When_Valid()
        {
            using var context = BuildContext(nameof(CreatePrescription_Should_Succeed_When_Valid));
            var doctorUser = new IdentityUser { Id = "d1", Email = "dr@hospital.com" };
            context.Users.Add(doctorUser);
            context.Doctors.Add(new Doctor { Id = 1, FullName = "Dr. A", UserId = "d1", User = doctorUser });
            context.Appointments.Add(new Appointment { Id = 1, DoctorId = 1, PatientId = 1, Date = DateTime.Now.AddDays(1), Status = "Confirmed" });
            await context.SaveChangesAsync();

            var controller = BuildController(context);
            controller.MockAuthenticatedUser("d1", "Doctor", email: "dr@hospital.com");

            var dto = new PrescriptionCreateDto { AppointmentId = 1, Medication = "Ibuprofen", Dosage = "Once a day", Instructions = "Take with water" };

            var result = await controller.CreatePrescription(dto);

            Assert.IsType<OkObjectResult>(result);
            var saved = await context.Prescriptions.SingleAsync();
            Assert.Equal("Ibuprofen", saved.Medication);
            Assert.Equal(1, saved.AppointmentId);
        }
    }
}
