using Microsoft.EntityFrameworkCore;
using SmartLife.Properties;


namespace SmartLife.StudentProperties;


#region [PO] Data_Entity_Model / Persistent_Object
// Part of what follows is DataBase Entity Model
public class StudentInformation
{
	public required string StudentIdentification { get; init; }
	public string Name { get; set; } = string.Empty;
	public string Class { get; set; } = string.Empty;
	public int EnrollmentYear { get; set; }

	public List<StudentScoreInformation> Scores { get; set; } = new();
	public List<StudentActivityInformation> Activities { get; set; } = new();
	public List<ClubMember> ClubMembers { get; set; } = new();
}

public class StudentScoreInformation
{
	public int Id { get; set; }
	public required string Subject { get; set; }
	public int Score { get; set; }
	
	public string StudentIdentification { get; set; } = string.Empty;
}
// Here is the end of PO/Entity
#endregion [PO] Data_Entity_Model / Persistent_Object



#region [DTO] Data_Transfer_Objects
// Part of what follows is Data Transformer Object
public record StudentInformationDto
{
	public string StudentIdentification { get; init; } =  string.Empty;
	public string Name { get; init; } = string.Empty;
	public string Class { get; init; } =  string.Empty;
	public int EnrollmentYear { get; init; } 
}

public record UpdateStudentDto
{
	public string? Name { get; set; } = string.Empty;
	public string? Class { get; set; } = string.Empty;
	public int? EnrollmentYear { get; set; } = null;
}

public record StudentScoreDto
{
	public required string Subject { get; init; }
	public decimal Score { get; init; }
}

// Only used for StudentDetailDto
public record StudentClubDetailDto
{
	public int ClubId { get; init; }
	public string ClubName { get; init; } = string.Empty;
	public string Role { get; init; } = string.Empty;
	public DateTime JoinDate { get; init; }
}

public record StudentDetailDto
{
	public string StudentIdentification { get; init; } = string.Empty;
	public string Name { get; init; } = string.Empty;
	public string Class { get; init; } = string.Empty;
	public int EnrollmentYear { get; init; }

	public List<StudentScoreDto> Scores { get; set; } = new();
	public List<StudentActivityDto> Activities { get; set; } = new();
	public List<StudentClubDetailDto> Clubs { get; init; } = new();
}

public record StudentStatsDto
{
	public int TotalCount { get; init; }	// 总考试科目数
	public int TotalScore { get; init; }	// 总分
	public double AverageScore { get; init; }	// 平均分
	public int MaxScore { get; init; }	// 最高分
	public int MinScore { get; init; }	// 最低分
}
// Here is the end of DTO
#endregion [DTO] Data_Transfer_Objects



public static class StudentInformationOperation
{
	public static void StudentInformationOperate(this IEndpointRouteBuilder app)
	{
		// [HttpGet]
		// [List][Student]
		// To get students' information
		app.MapGet("/", async (AppDbContext db) =>
		{
			var list = await db.StudentCollection.ToListAsync();
			return Results.Ok(list);
		});
		
		// [HttpGet]
		// [~Without_Score][Student]
		// Get a student's information by StudentId(StudentIdentification)
		// Getting information has not Scores
		app.MapGet("/{studentId}", async (AppDbContext db, string studentId) =>
		{
			var student = await db.StudentCollection
				.FirstOrDefaultAsync(x => x.StudentIdentification == studentId);
			if (student is null)
			{
				return Results.NotFound($"未找到学号为 {studentId} 的学生!");
			}

			var retval = new StudentInformationDto
			{
				StudentIdentification = student.StudentIdentification,
				Name = student.Name,
				Class = student.Class,
				EnrollmentYear = student.EnrollmentYear
			};
			
			return Results.Ok(retval);
		});
		
		// [HttpGet]
		// [~Only_Score][Student]
		// To get a student's Scores by StudentId
		app.MapGet("/{studentId}/scores", async (AppDbContext db, string studentId) =>
		{
			var student = await db.StudentCollection
				.FirstOrDefaultAsync(x => x.StudentIdentification == studentId);
			if (student is null)
			{
				return Results.NotFound($"未找到学号为 {studentId} 的学生!");
			}

			var scores = await db.StudentScoreCollection
				.Where(x => x.StudentIdentification == studentId)
				.Select(x => new StudentScoreDto
				{
					Subject = x.Subject,
					Score = x.Score
				}).ToListAsync();

			return Results.Ok(scores);
		});
		
		// [HttpGet]
		// [~All_Information][Student]
		// To get all of a student's information (with Scores and Activities)
		app.MapGet("/{studentId}/detail", async (AppDbContext db, string studentId) =>
		{
			var student = await db.StudentCollection
				.Include(x => x.Scores)
				.Include(x => x.Activities)
				.Include(x => x.ClubMembers)
				.FirstOrDefaultAsync(x => x.StudentIdentification == studentId);
			if (student is null)
			{
				return Results.NotFound($"未找到学号为 {studentId} 的学生!");
			}

			var retval = new StudentDetailDto
			{
				StudentIdentification = student.StudentIdentification,
				Name = student.Name,
				Class = student.Class,
				EnrollmentYear = student.EnrollmentYear,

				Scores = student.Scores.Select(s => new StudentScoreDto
				{
					Subject = s.Subject,
					Score = s.Score
				}).ToList(),
				
				Activities = student.Activities.Select(x => new StudentActivityDto
				{
					ActivityName = x.ActivityName,
					Role = x.Role,
					ActivityDate = x.ActivityDate
				}).ToList(),
				
				Clubs = student.ClubMembers.Select(cm =>
				{
					var clubInfo = db.ClubCollection.FirstOrDefault(c => c.Id == cm.ClubId);
					return new StudentClubDetailDto
					{
						ClubId = cm.ClubId,
						ClubName = string.IsNullOrEmpty(clubInfo?.ClubName) ? "Unknown Club" : clubInfo.ClubName,
						Role = cm.Role,
						JoinDate = cm.JoinDate
					};
				}).ToList()
			};
			
			return Results.Ok(retval);
		});
		
		// [HttpGet]
		// [~Statistic][Student]
		// To calculate score statistics for a certain student
		app.MapGet("/{studentId}/stats", async (AppDbContext db, string studentId) =>
		{
			// 1. find all the statistic of certain student
			var scores = await db.StudentScoreCollection
				.Where(x => x.StudentIdentification == studentId)
				.ToListAsync();
			// 2. if the student have none exam then return 0 as default parameter  
			if (scores.Count == 0)
			{
				return Results.Ok(new StudentStatsDto());
			}

			var stats = new StudentStatsDto
			{
				TotalCount = scores.Count,
				TotalScore = scores.Sum(x => x.Score),
				// Math.Round 保留一位小数
				AverageScore = Math.Round(scores.Average(x => x.Score), 1),
				MaxScore = scores.Max(x => x.Score),
				MinScore = scores.Min(x => x.Score)
			};

			return Results.Ok(stats);
		});

		// [HttpPost]
		// [~Add][Student]
		// To Add a new student
		app.MapPost("/", async (AppDbContext db, StudentInformationDto dto) =>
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
			
			return Results.Created($"/{dto.StudentIdentification}", newStudent);
		});
		
		// [HttpPost]
		// [~Add][Score]
		// To add a score(of a class) for a student
		app.MapPost("/{studentId}/scores", async (AppDbContext db, string studentId, StudentScoreDto dto) =>
		{
			var student = await db.StudentCollection
				.FirstOrDefaultAsync(x => x.StudentIdentification == studentId);
			if (student is null)
			{
				return Results.NotFound($"未找到学号为 {studentId} 的学生!");
			}

			var newScore = new StudentScoreInformation
			{
				Subject = dto.Subject,
				Score = (int)dto.Score,
				StudentIdentification = studentId
			};
			
			db.StudentScoreCollection.Add(newScore);
			await db.SaveChangesAsync();
			
			return Results.Created($"/{studentId}/scores", newScore);
		});
		
		// [HttpPatch]
		// [~Change][Student]
		// To change an information of a student
		app.MapPatch("/{studentId}", async (AppDbContext db, String studentId, UpdateStudentDto dto) =>
		{
			// 1. find the information of certain student
			var student = await db.StudentCollection
				.FirstOrDefaultAsync(x => x.StudentIdentification == studentId);
			
			// 2. Return 404 if not found
			if (student is null)
			{
				return Results.NotFound($"未找到学号为 {studentId} 的学生!");
			}
			
			// 3. change the property of student if not null
			if (dto.Name is not null)
			{
				student.Name = dto.Name;
			}

			if (dto.Class is not null)
			{
				if (!string.IsNullOrWhiteSpace(dto.Class))
				{
					student.Class = dto.Class;
				}
			}

			if (dto.EnrollmentYear is not null)
			{
				student.EnrollmentYear = dto.EnrollmentYear.Value;
			}

			await db.SaveChangesAsync();
			
			return Results.NoContent();
		});
		
		// [HttpDelete]
		// [~Delete][Student]
		// To delete a student
		app.MapDelete("/{studentId}", async (AppDbContext db, string studentId) =>
		{
			var student = await db.StudentCollection
				.FirstOrDefaultAsync(x => x.StudentIdentification == studentId);
			if (student is null)
			{
				return Results.NotFound($"未找到学号为 {studentId} 的学生!");
			}
			
			db.StudentCollection.Remove(student);
			
			await db.SaveChangesAsync();
			// return 204 No Content for there's no need to return content
			return Results.NoContent();
		});
	}
}