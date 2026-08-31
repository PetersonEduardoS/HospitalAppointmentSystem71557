using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Security.Claims;
using Hospital.Tests.Helpers;


namespace Hospital.Tests.Helpers
{
    public static class ControllerTestExtensions
    {
        public static void MockAuthenticatedUser(this ControllerBase controller, string userId, string role = "Patient", string? email = null)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userId),
                new Claim(ClaimTypes.Role, role) // Added
            };

            // Some controllers (e.g. UpdateStatus, PrescriptionsController) look up the
            // current user by email via User.Identity.Name, which maps to ClaimTypes.Name.
            if (!string.IsNullOrWhiteSpace(email))
            {
                claims.Add(new Claim(ClaimTypes.Name, email));
            }

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(claims, "mock"))
                }
            };
        }

    }
}
