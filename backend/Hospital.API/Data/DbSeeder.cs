using Bogus;
using Hospital.API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Hospital.API.Data;


namespace Hospital.API.Data
{
    public class DbSeeder
    {
        public static async Task SeedPatientsAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

            if (await context.Patients.AnyAsync()) return;

            var faker = new Faker();
            var fakeUsers = new List<IdentityUser>();
            var fakePatients = new List<Patient>();

            for (int i = 0; i < 1000; i++)
            {
                var email = faker.Internet.Email();

                var user = new IdentityUser
                {
                    UserName = email,
                    Email = email
                };

                var result = await userManager.CreateAsync(user, "Senha123!");

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, "Patient");

                    var patient = new Patient
                    {
                        FullName = faker.Name.FullName(),
                        DateOfBirth = faker.Date.Past(50, DateTime.Today.AddYears(-18)),
                        UserId = user.Id
                    };

                    fakePatients.Add(patient);
                }
            }

            context.Patients.AddRange(fakePatients);
            await context.SaveChangesAsync();
        }
    }
}
