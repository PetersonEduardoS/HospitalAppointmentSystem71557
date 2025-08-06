using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Hospital.Tests.Helpers;


namespace Hospital.Tests.Helpers
{
    public static class ControllerTestExtensions
    {
        public static void MockAuthenticatedUser(this ControllerBase controller, string userId, string role = "Patient")
        {
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(new[]
                    {
                new Claim(ClaimTypes.NameIdentifier, userId),
                new Claim(ClaimTypes.Role, role) // ✅ Adicionado
            }, "mock"))
                }
            };
        }

    }
}
