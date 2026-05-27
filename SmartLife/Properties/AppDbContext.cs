using Microsoft.EntityFrameworkCore;
using SmartLife.StudentProperties;


namespace SmartLife.Properties;


public class AppDbContext : DbContext
{
	// (Main) Constructor (function)
	// To call base's(father's) Constructor (function)
	public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
	
	// Student SQL
	public DbSet<StudentInformation> StudentCollection => Set<StudentInformation>();
	
	// Score SQL
	public DbSet<StudentScoreInformation>  StudentScoreCollection => Set<StudentScoreInformation>();
	
	// Activity SQL
	public DbSet<StudentActivityInformation> StudentActivityCollection => Set<StudentActivityInformation>();
	
	// Club SQL
	public DbSet<ClubInformation>  ClubCollection => Set<ClubInformation>();
	
	// Club Member SQL
	public DbSet<ClubMember>  ClubMemberCollection => Set<ClubMember>();

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);

		#region [Student] Student_Settings
		// Part of what follows is SETTINGS for Student
		modelBuilder.Entity<StudentInformation>()
			.Property(x => x.Name)
			.HasMaxLength(64)
			.IsRequired();

		modelBuilder.Entity<StudentInformation>()
			.Property(x => x.Class)
			.HasMaxLength(16)
			.IsRequired();

		modelBuilder.Entity<StudentInformation>()
			.Property(x => x.StudentIdentification)
			.HasMaxLength(16)
			.IsRequired();

		modelBuilder.Entity<StudentInformation>()
			.Property(x => x.EnrollmentYear)
			.HasMaxLength(8);
		// Here is the end of SETTINGS for Student
		#endregion [Student] Student_Settings

		
		
		#region [Score] Score_Settings
		// Part of what follows is SETTINGS for Score
		modelBuilder.Entity<StudentScoreInformation>()
			.Property(x => x.StudentIdentification)
			.HasMaxLength(16)
			.IsRequired();
		
		modelBuilder.Entity<StudentScoreInformation>()
			.Property(x => x.Subject)
			.HasMaxLength(128)
			.IsRequired();
		// Here is the end of SETTINGS for Score
		#endregion [Score] Score_Settings
		
		
		
		#region [Activaty] Activity_Settings
		// Part of what follows is SETTINGS for Activity
		modelBuilder.Entity<StudentActivityInformation>()
			.Property(x => x.StudentIdentification)
			.HasMaxLength(16);
		
		modelBuilder.Entity<StudentActivityInformation>()
			.Property(x => x.ActivityName)
			.HasMaxLength(128)
			.IsRequired();

		modelBuilder.Entity<StudentActivityInformation>()
			.Property(x => x.Role)
			.HasMaxLength(64);
		// here is the end of settings for Activaty
		#endregion [Activity] Activity_Settings
		
		
		
		#region [Club] Club_Settings
		// Part of what follows is SETTINGS for Club
		modelBuilder.Entity<ClubInformation>()
			.Property(x => x.ClubName)
			.HasMaxLength(64);
		
		modelBuilder.Entity<ClubInformation>()
			.Property(x => x.ClubDescription)
			.HasMaxLength(512);
		
		modelBuilder.Entity<ClubInformation>()
			.Property(x => x.ClubManager)
			.HasMaxLength(64);
		// here is the end of settings for Club
		#endregion [Club] Club_Settings
		
		
		
		#region [ClubMember] Club_Member_Settings
		// Part of what follows is for Club Member
		modelBuilder.Entity<ClubMember>()
			.Property(x => x.StudentIdentification)
			.HasMaxLength(16)
			.IsRequired();
		
		modelBuilder.Entity<ClubMember>()
			.Property(x => x.Role)
			.HasMaxLength(64);
		// Here is the end of settings for Club Member
		#endregion [ClubMember] Club_Member_Settings
	}
}