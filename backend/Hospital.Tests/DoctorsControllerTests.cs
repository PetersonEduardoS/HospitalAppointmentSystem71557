using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Hospital.API.Controllers;
using Hospital.API.Data;
using Hospital.API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Hospital.Tests
{
    public class DoctorsControllerTests
    {
        private static ApplicationDbContext BuildContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(dbName)
                .Options;
            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task GetAllDoctors_Should_ReturnAllDoctorsWithEmail()
        {
            using var context = BuildContext(nameof(GetAllDoctors_Should_ReturnAllDoctorsWithEmail));
            var user = new IdentityUser { Id = "d1", Email = "dr@hospital.com" };
            context.Users.Add(user);
            context.Doctors.Add(new Doctor { Id = 1, FullName = "Dr. Test", Specialty = "Cardiology", UserId = "d1", User = user });
            await context.SaveChangesAsync();

            var controller = new DoctorsController(context);

            var result = await controller.GetAllDoctors();

            var ok = Assert.IsType<OkObjectResult>(result);
            var doctors = Assert.IsAssignableFrom<IEnumerable<object>>(ok.Value).ToList();
            Assert.Single(doctors);

            var emailProperty = doctors[0].GetType().GetProperty("Email");
            Assert.NotNull(emailProperty);
            Assert.Equal("dr@hospital.com", emailProperty!.GetValue(doctors[0]));
        }

        [Fact]
        public async Task DeleteDoctor_Should_ReturnNotFound_When_DoctorDoesNotExist()
        {
            using var context = BuildContext(nameof(DeleteDoctor_Should_ReturnNotFound_When_DoctorDoesNotExist));
            var controller = new DoctorsController(context);

            var result = await controller.DeleteDoctor(999);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task DeleteDoctor_Should_RemoveDoctorAndAssociatedUser_When_DoctorExists()
        {
            using var context = BuildContext(nameof(DeleteDoctor_Should_RemoveDoctorAndAssociatedUser_When_DoctorExists));
            var user = new IdentityUser { Id = "d1", Email = "dr@hospital.com" };
            context.Users.Add(user);
            context.Doctors.Add(new Doctor { Id = 1, FullName = "Dr. Test", Specialty = "Cardiology", UserId = "d1", User = user });
            await context.SaveChangesAsync();

            var controller = new DoctorsController(context);

            var result = await controller.DeleteDoctor(1);

            Assert.IsType<OkObjectResult>(result);
            Assert.Empty(context.Doctors);
            Assert.Null(await context.Users.FindAsync("d1"));
        }
    }
}
