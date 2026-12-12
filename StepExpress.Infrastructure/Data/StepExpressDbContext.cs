using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StepExpress.Domain.Models.Entities;

namespace StepExpress.Infrastructure.Data
{

	public class StepExpressDbContext : IdentityDbContext<ApplicationUser>
	{
		public StepExpressDbContext(DbContextOptions<StepExpressDbContext> options)
			: base(options) { }

		public DbSet<Truck> Trucks { get; set; }
		public DbSet<Driver> Drivers { get; set; }
		public DbSet<Route> Routes { get; set; }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);

			// Add any additional entity configurations or constraints here
		}
	}
}
