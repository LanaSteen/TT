using Microsoft.AspNetCore.Identity;

namespace StepExpress.Domain.Models.Entities
{
	
	public class ApplicationUser : IdentityUser
	{
		public string FirstName { get; set; }
		public string LastName { get; set; }
		public bool IsActive { get; set; } = true;
		public ICollection<Route> Routes { get; set; } = new List<Route>();
	}
}
