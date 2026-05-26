using Microsoft.EntityFrameworkCore;

namespace SmartLife.Properties;

public class AppDbContext : DbContext
{
	public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
	public DbSet<StudentInformation> StudentCollection => Set<StudentInformation>();
	public DbSet<StudentScoreInformation>  StudentScoreCollection => Set<StudentScoreInformation>();
}