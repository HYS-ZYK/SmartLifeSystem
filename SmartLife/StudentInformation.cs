using Microsoft.EntityFrameworkCore;
using SmartLife.Properties;

namespace SmartLife;

public class StudentInformation
{
	public required string StudentIdentification { get; init; }
	public string Name { get; set; } = string.Empty;
	public string Class { get; set; } = string.Empty;
	public int EnrollmentYear { get; set; }
}

public record CreatedStudentDto
{
	public string StudentIdentification { get; init; } = string.Empty;
	public string Name { get; init; } = string.Empty;
	public string Class { get; init; } = string.Empty;
	public int EnrollmentYear { get; init; } 
}

public static class StudentInformationOperation
{
	public static void StudentInformationOperate(this IEndpointRouteBuilder app)
	{
		// [HttpGet]
		// To get students' information
		app.MapGet("/", async (AppDbContext db) =>
		{
			var list = await db.StudentCollection.ToListAsync();
			return Results.Ok(list);
		});
		
		// [HttpGet]
		// Get a student's information by StudentId(StudentIdentification)
		app.MapGet("/{studentId}", async (AppDbContext db, string studentId) =>
		{
			var list = await db.StudentCollection
				.FirstOrDefaultAsync(x => x.StudentIdentification == studentId);
			
			return Results.Ok(list);
		});
		
		// [HttpPost]
		// To Add a new student
		app.MapPost("/", async (AppDbContext db, CreatedStudentDto dto) =>
		{
			if (string.IsNullOrWhiteSpace(dto.StudentIdentification))
			{
				return Results.BadRequest("学号不能为空！");
			}

			var newStudent = new StudentInformation
			{
				StudentIdentification = dto.StudentIdentification,
				Name = dto.Name,
				EnrollmentYear = dto.EnrollmentYear,
				Class = string.IsNullOrEmpty(dto.Class) ? "未分配" : dto.Class
			};
			
			db.StudentCollection.Add(newStudent);
			await db.SaveChangesAsync();
			
			return Results.Created($"students/{dto.StudentIdentification}", newStudent);
		});
	}
}