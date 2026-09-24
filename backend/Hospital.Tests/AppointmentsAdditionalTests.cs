using System;
using System.Collections.Generic;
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
    // Additional coverage for AppointmentsController beyond CreateAppointment:
    // cancellation window, ownership checks and role-scoped listing.
    public class AppointmentsAdditionalTests
    {
        private static AppointmentsController BuildController(ApplicationDbContext context)
        {
            var store = new Mock<IUserStore<IdentityUser>>();
            var mockUserManager = new Mock<UserManager<IdentityUser>>(
                store.Object, null!, null!, null!, null!, null!, null!, null!, null!
            );
            var mockEmailService = new Mock<IEmailService>();
            return new AppointmentsController(context, mockUserManager.Object, mockEmailService.Object);
        }

        private static ApplicationDbContext BuildContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(dbName)
                .Options;
            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task CancelAppointment_Should_ReturnNotFound_When_AppointmentDoesNotExist()
        {
            using var context = BuildContext(nameof(CancelAppointment_Should_ReturnNotFound_When_AppointmentDoesNotExist));
            var controller = BuildController(context);

            var result = await controller.CancelAppointment(999);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task CancelAppointment_Should_ReturnBadRequest_When_AlreadyCancelled()
        {
            using var context = BuildContext(nameof(CancelAppointment_Should_ReturnBadRequest_When_AlreadyCancelled));
            context.Appointments.Add(new Appointment
            {
                Id = 1,
                DoctorId = 1,
                PatientId = 1,
                Date = DateTime.Now.AddDays(5),
                Status = "Cancelled"
            });
            await context.SaveChangesAsync();
            var controller = BuildController(context);

            var result = await controller.CancelAppointment(1);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task CancelAppointment_Should_ReturnBadRequest_When_LessThan48HoursAway()
        {
            using var context = BuildContext(nameof(CancelAppointment_Should_ReturnBadRequest_When_LessThan48HoursAway));
            context.Appointments.Add(new Appointment
            {
                Id = 1,
                DoctorId = 1,
                PatientId = 1,
                Date = DateTime.Now.AddHours(10),
                Status = "Confirmed"
            });
            await context.SaveChangesAsync();
            var controller = BuildController(context);

            var result = await controller.CancelAppointment(1);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task CancelAppointment_Should_Succeed_When_MoreThan48HoursAway()
        {
            using var context = BuildContext(nameof(CancelAppointment_Should_Succeed_When_MoreThan48HoursAway));
            context.Appointments.Add(new Appointment
            {
                Id = 1,
                DoctorId = 1,
                PatientId = 1,
                Date = DateTime.Now.AddDays(5),
                Status = "Confirmed"
            });
            await context.SaveChangesAsync();
            var controller = BuildController(context);

            var result = await controller.CancelAppointment(1);

            Assert.IsType<OkObjectResult>(result);
            var updated = await context.Appointments.FindAsync(1);
            Assert.Equal("Cancelled", updated!.Status);
        }

        [Fact]
        public async Task CreateAppointment_Should_ReturnBadRequest_When_DateIsInThePast()
        {
            using var context = BuildContext(nameof(CreateAppointment_Should_ReturnBadRequest_When_DateIsInThePast));
            var controller = BuildController(context);
            controller.MockAuthenticatedUser("p1");

            var appointment = new Appointment
            {
                DoctorId = 1,
                Date = DateTime.Now.AddDays(-1)
            };

            var result = await controller.CreateAppointment(appointment);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task GetMyAppointments_Should_ReturnOnlyPatientsOwnAppointments()
        {
            using var context = BuildContext(nameof(GetMyAppointments_Should_ReturnOnlyPatientsOwnAppointments));
            var patient = new Patient { Id = 1, FullName = "Patient One", UserId = "p1" };
            var otherPatient = new Patient { Id = 2, FullName = "Patient Two", UserId = "p2" };
            context.Patients.AddRange(patient, otherPatient);
            context.Appointments.AddRange(
                new Appointment { Id = 1, DoctorId = 1, PatientId = 1, Date = DateTime.Now.AddDays(1), Status = "Confirmed" },
                new Appointment { Id = 2, DoctorId = 1, PatientId = 2, Date = DateTime.Now.AddDays(1), Status = "Confirmed" }
            );
            await context.SaveChangesAsync();

            var controller = BuildController(context);
            controller.MockAuthenticatedUser("p1");

            var result = await controller.GetMyAppointments();

            var ok = Assert.IsType<OkObjectResult>(result);
            var appointments = Assert.IsType<List<Appointment>>(ok.Value);
            Assert.Single(appointments);
            Assert.Equal(1, appointments[0].PatientId);
        }

        [Fact]
        public async Task GetMyAppointments_Should_ReturnOnlyDoctorsOwnAppointments()
        {
            using var context = BuildContext(nameof(GetMyAppointments_Should_ReturnOnlyDoctorsOwnAppointments));
            var doctor = new Doctor { Id = 1, FullName = "Dr. A", UserId = "d1" };
            context.Doctors.Add(doctor);
            context.Appointments.AddRange(
                new Appointment { Id = 1, DoctorId = 1, PatientId = 1, Date = DateTime.Now.AddDays(1), Status = "Confirmed" },
                new Appointment { Id = 2, DoctorId = 2, PatientId = 1, Date = DateTime.Now.AddDays(1), Status = "Confirmed" }
            );
            await context.SaveChangesAsync();

            var controller = BuildController(context);
            controller.MockAuthenticatedUser("d1");

            var result = await controller.GetMyAppointments();

            var ok = Assert.IsType<OkObjectResult>(result);
            var appointments = Assert.IsType<List<Appointment>>(ok.Value);
            Assert.Single(appointments);
            Assert.Equal(1, appointments[0].DoctorId);
        }

        [Fact]
        public async Task GetMyAppointments_Should_ReturnForbid_When_UserIsNeitherPatientNorDoctor()
        {
            using var context = BuildContext(nameof(GetMyAppointments_Should_ReturnForbid_When_UserIsNeitherPatientNorDoctor));
            var controller = BuildController(context);
            controller.MockAuthenticatedUser("ghost");

            var result = await controller.GetMyAppointments();

            Assert.IsType<ForbidResult>(result);
        }

        [Fact]
        public async Task UpdateStatus_Should_ReturnBadRequest_When_StatusIsInvalid()
        {
            using var context = BuildContext(nameof(UpdateStatus_Should_ReturnBadRequest_When_StatusIsInvalid));
            context.Appointments.Add(new Appointment { Id = 1, DoctorId = 1, PatientId = 1, Date = DateTime.Now.AddDays(1), Status = "Pending" });
            await context.SaveChangesAsync();
            var controller = BuildController(context);

            var result = await controller.UpdateStatus(1, "NotARealStatus");

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task UpdateStatus_Should_ReturnForbid_When_DoctorDoesNotOwnAppointment()
        {
            using var context = BuildContext(nameof(UpdateStatus_Should_ReturnForbid_When_DoctorDoesNotOwnAppointment));
            var loggedInDoctorUser = new IdentityUser { Id = "d1", Email = "dr.a@hospital.com" };
            var ownerDoctorUser = new IdentityUser { Id = "d2", Email = "dr.b@hospital.com" };
            context.Users.AddRange(loggedInDoctorUser, ownerDoctorUser);
            context.Doctors.AddRange(
                new Doctor { Id = 1, FullName = "Dr. A", UserId = "d1", User = loggedInDoctorUser },
                new Doctor { Id = 2, FullName = "Dr. B", UserId = "d2", User = ownerDoctorUser }
            );
            context.Appointments.Add(new Appointment { Id = 1, DoctorId = 2, PatientId = 1, Date = DateTime.Now.AddDays(1), Status = "Pending" });
            await context.SaveChangesAsync();

            var controller = BuildController(context);
            controller.MockAuthenticatedUser("d1", "Doctor", email: "dr.a@hospital.com");

            var result = await controller.UpdateStatus(1, "Accepted");

            Assert.IsType<ForbidResult>(result);
        }

        [Fact]
        public async Task UpdateStatus_Should_Succeed_When_DoctorOwnsAppointment()
        {
            using var context = BuildContext(nameof(UpdateStatus_Should_Succeed_When_DoctorOwnsAppointment));
            var doctorUser = new IdentityUser { Id = "d1", Email = "dr.a@hospital.com" };
            context.Users.Add(doctorUser);
            context.Doctors.Add(new Doctor { Id = 1, FullName = "Dr. A", UserId = "d1", User = doctorUser });
            context.Appointments.Add(new Appointment { Id = 1, DoctorId = 1, PatientId = 1, Date = DateTime.Now.AddDays(1), Status = "Pending" });
            await context.SaveChangesAsync();

            var controller = BuildController(context);
            controller.MockAuthenticatedUser("d1", "Doctor", email: "dr.a@hospital.com");

            var result = await controller.UpdateStatus(1, "Accepted");

            Assert.IsType<OkObjectResult>(result);
            var updated = await context.Appointments.FindAsync(1);
            Assert.Equal("Accepted", updated!.Status);
        }
    }
}
