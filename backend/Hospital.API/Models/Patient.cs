using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;


namespace Hospital.API.Models
{
	public class Patient
	{
		[Key]
		public int Id { get; set; }

		[Required]
		public string FullName { get; set; } = string.Empty;

		public DateTime DateOfBirth { get; set; }

		public string? UserId { get; set; }

		[ForeignKey("UserId")]
		public IdentityUser? User { get; set; }

		public ICollection<Appointment>? Appointments { get; set; }
	}
}
