using Microsoft.EntityFrameworkCore;
using SmartLife.Properties;

namespace SmartLife.StudentProperties;


#region [PO] Data_Entity_Model / Persistent_Object
// Part of what follows is Data Entity Model
public class ClubInformation
{
	public int Id { get; set; }
	public required string ClubName { get; set; } = string.Empty;
	public string ClubDescription { get; set; } = string.Empty;
	public string ClubManager { get; set; } = string.Empty;

	public List<ClubMember> Members { get; set; } = new();
}

public class ClubMember
{
	public int Id { get; set; }
	// To bind a certain Club
	public int ClubId { get; set; }
	// To bind a certain Student
	public string StudentIdentification { get; set; } = string.Empty;
	
	// Secondary Data
	public string Role { get; set; } = "Normal Member";
	public DateTime JoinDate { get; set; } = DateTime.Now;
}
// Here is the end of Data Entity Model
#endregion [PO] Data_Entity_Model / Persistent_Object



#region [DTO] Data_Entity_Model
// Part of what follows is Data Entity Model
public record ClubInformationDto
{
	public string ClubName { get; set; } = string.Empty;
	public string ClubDescription { get; set; } = string.Empty;
	public string ClubManager { get; set; } = string.Empty;
}

public record JoinClubDto
{
	public required string StudentIdentification { get; set; } = string.Empty;
	public string Role { get; set; } = "Normal Member";
}
// Here is the end of Data Entity Model
#endregion [DTO] Data_Entity_Model



public static class ClubInformationOperation
{
	public static void ClubInformationOperate(this IEndpointRouteBuilder app)
	{
		// [HttpPost]
		// [~Create][Club]
		// To Create A new Club
		app.MapPost("/clubs", async (AppDbContext db, ClubInformationDto dto) =>
		{
			if (string.IsNullOrWhiteSpace(dto.ClubName))
			{
				return Results.BadRequest("社团名称不能为空!");
			}

			var newClub = new ClubInformation
			{
				ClubName = dto.ClubName,
				ClubDescription = dto.ClubDescription,
				ClubManager = dto.ClubManager
			};

			db.ClubCollection.Add(newClub);
			await db.SaveChangesAsync();

			return Results.Created($"/clubs/{newClub.Id}", newClub);
		});
		
		// [HttpPost]
		// [~Register][Club]
		// To register a student for club (Many <=> Many)
		app.MapPost("/clubs/{clubId}/members", async (AppDbContext db, int clubId, JoinClubDto dto) =>
		{
			var club = await db.ClubCollection
				.FirstOrDefaultAsync(x => x.Id == clubId);
			if (club is null)
			{
				return Results.NotFound($"未查询到该社团!");
			}

			var student = await db.StudentCollection
				.FirstOrDefaultAsync(x => x.StudentIdentification == dto.StudentIdentification);
			if (student is null)
			{
				return Results.NotFound($"未找到学号为 {dto.StudentIdentification} 的学生!");
			}

			var alreadyJoined = await db.ClubMemberCollection
				.AnyAsync(x =>
					x.ClubId == clubId && x.StudentIdentification == dto.StudentIdentification);
			if (alreadyJoined)
			{
				return Results.BadRequest("该学生已是该社团成员!");
			}

			var newMember = new ClubMember
			{
				ClubId = clubId,
				StudentIdentification = dto.StudentIdentification,
				Role = dto.Role,
				JoinDate = DateTime.Now
			};

			db.ClubMemberCollection.Add(newMember);
			await db.SaveChangesAsync();

			return Results.Created($"/clubs/{clubId}/members/{newMember.Id}", newMember);
		});
		
		// [HttpGet]
		// [~All_Students(Members)][List][Member]
		// To get all_students of certain_club
		app.MapGet("/clubs/{clubId}", async (AppDbContext db, int clubId) =>
		{
			var club = await db.ClubCollection
				.FirstOrDefaultAsync(x => x.Id == clubId);
			if (club is null)
			{
				return Results.NotFound("未找到该社团数据!");
			}

			var membersList = await db.ClubMemberCollection
				.Where(x => x.ClubId == clubId)
				.Join(db.StudentCollection,
					member => member.StudentIdentification,
					student => student.StudentIdentification,
					(member, student) => new
					{
						student.StudentIdentification,
						student.Name,
						student.Class,
						member.Role,
						member.JoinDate
					}).ToListAsync();
			return Results.Ok(membersList);
		});
		
		// [HttpGet]
		// [~Which_Club][Student(Member)]
		// To know "How many clubs has the fxxking student joined?"
		app.MapGet("/students/{studentId}/clubs", async (AppDbContext db, string studentId) =>
		{
			var studentExists = await db.StudentCollection.AnyAsync(x => x.StudentIdentification == studentId);
			if (!studentExists) return Results.NotFound($"未找到学号为 {studentId} 的学生！");

			var clubs = await db.ClubMemberCollection
				.Where(x => x.StudentIdentification == studentId)
				// biding the club graph(关联社团表)
				.Join(db.ClubCollection,
					member => member.ClubId,
					club => club.Id,
					(member, club) => new
					{
						club.Id,
						club.ClubName,
						member.Role,
						member.JoinDate
					})
				.ToListAsync();

			return Results.Ok(clubs);
		});
		
		// [HttpDelete]
		// [~Kick/Quit][Club]
		// To remove a student from a certain club (Expel or Quit)
		app.MapDelete("/clubs/{clubId:int}/members/{studentId}", async (AppDbContext db, int clubId, string studentId) =>
		{
			var membership = await db.ClubMemberCollection
				.FirstOrDefaultAsync(x => x.ClubId == clubId && x.StudentIdentification == studentId);
			if (membership is null)
			{
				return Results.NotFound($"在该社团中未找到成员!");
			}

			db.ClubMemberCollection.Remove(membership);
			await db.SaveChangesAsync();

			return Results.NoContent();
		});
	}
}