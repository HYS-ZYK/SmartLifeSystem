using SmartLife.Properties;
using Microsoft.EntityFrameworkCore;

namespace SmartLife.StudentProperties;


#region [PO] Data_Entity_Model / Persistent_Object
// Part of what follows is Data Entity Model
public class StudentActivityInformation
{
	public int Id { get; set; }
	public required string ActivityName { get; set; }
	public string? Role { get; set; }
	public DateTime ActivityDate { get; set; }
	
	// Biding with student
	public string StudentIdentification { get; set; } = string.Empty;
}
// Here is the end of Data Entity Model
#endregion [PO] Data_Entity_Model / Persistent_Object



#region [DTO] Data_Transfer_Object
// Part of what follows is Data Transfer Object
public class StudentActivityDto
{
	public required string ActivityName { get; init; }
	public string? Role { get; init; }
	public DateTime ActivityDate { get; init; }
}

public record BulkRegisterActivityDto
{
	public required string ActivityName { get; init; }
	public string? Role { get; init; }
	public DateTime ActivityDate { get; init; }
        
	// 🎯 To receive a List from frontpage such as ["202601", "202602", "202603"]
	public required List<string> StudentIds { get; init; } 
}
// Here is the end of Data Transfer Object
#endregion [DTO] Data_Transfer_Object



public static class ActivityInformationOperation
{
	public static void StudentActivityOperate(this IEndpointRouteBuilder app)
	{
		// [HttpGet]
		// [~All_Activities][Activity][~ByStudent~]
		// To get all the activities that certain student has participated in
		app.MapGet("/{studentId}/activities", async (AppDbContext db, string studentId) =>
		{
			var student = await db.StudentCollection.AnyAsync(x => x.StudentIdentification == studentId);
			if (!student)
			{
				return Results.NotFound($"未找到学号为 {studentId} 的学生!");
			}

			var activities = await db.StudentActivityCollection
				.Where(x => x.StudentIdentification == studentId)
				.Select(x => new StudentActivityDto
				{
					ActivityName = x.ActivityName,
					Role = x.Role,
					ActivityDate = x.ActivityDate
				})
				.ToListAsync();

			return Results.Ok(activities);
		});

		// [HttpPost]
		// [~Register][Activity]
		// To register an activity for a certain student 
		app.MapPost("/{studentId}/activities", async (AppDbContext db, string studentId, StudentActivityDto dto) =>
			{
				var student =
					await db.StudentCollection.AnyAsync(x =>
						x.StudentIdentification == studentId);
				if (!student)
				{
					return Results.NotFound($"未找到学号为 {studentId} 的学生!");
				}

				var newActivity = new StudentActivityInformation
				{
					ActivityName = dto.ActivityName,
					Role = dto.Role,
					ActivityDate = dto.ActivityDate,
					StudentIdentification = studentId
				};

				db.StudentActivityCollection.Add(newActivity);
				await db.SaveChangesAsync();

				return Results.Created($"/{studentId}/activities", dto);
			});

		// [HttpPost]
		// [~Register][Activity]
		// To Add the same for all students in just 1 time
		app.MapPost("/activities/bulk-register", async (AppDbContext db, BulkRegisterActivityDto dto) =>
		{
			// 1.To Confirm it's NOT BLANK
			if (dto.StudentIds.Count == 0)
			{
				return Results.BadRequest("学生名单不能为空！");
			}

			// 2.To avoid the case that there's a student who is NOT EXIST in the DataBase
			var validStudentIds = await db.StudentCollection
				.Where(x => dto.StudentIds.Contains(x.StudentIdentification))
				.Select(x => x.StudentIdentification)
				.ToListAsync();
			if (validStudentIds.Count == 0)
			{
				return Results.BadRequest("名单中的学生在系统中均不存在！");
			}

			// 3.To pack the data into a List
			var newActivities = new List<StudentActivityInformation>();

			foreach (var studentId in validStudentIds)
			{
				newActivities.Add(new StudentActivityInformation
				{
					ActivityName = dto.ActivityName,
					Role = dto.Role,
					ActivityDate = dto.ActivityDate,
					StudentIdentification = studentId
				});
			}

			// 4.Use AddRange
			db.StudentActivityCollection.AddRange(newActivities);

			await db.SaveChangesAsync();

			return Results.Ok(
				new
				{
					Message = $"批量录入成功！共为 {validStudentIds.Count} 名学生录入了 {dto.ActivityName} 活动。",
					// return to frontpage that if there's INVALID DATA
					IgnoredCount = dto.StudentIds.Count - validStudentIds.Count 
				});
		});
	}
}