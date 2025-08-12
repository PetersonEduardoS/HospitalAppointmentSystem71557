using Microsoft.AspNetCore.Identity;

namespace Hospital.API.Models
{
    public class Doctor
    {
        public int Id { get; set; }

        public string UserId { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public string Specialty { get; set; } = string.Empty;

        public IdentityUser User { get; set; } = null!;
    }
}
