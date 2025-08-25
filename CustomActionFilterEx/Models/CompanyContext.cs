using Microsoft.EntityFrameworkCore;
using System.Security.Principal;

namespace CustomActionFilterEx.Models
{
	public class CompanyContext:DbContext
	{
		public CompanyContext(DbContextOptions<CompanyContext> opt) : base(opt)
		{ }

		public DbSet<ActionLog>	ActionLogs { get; set; }
	}
}
