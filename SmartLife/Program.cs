using Microsoft.EntityFrameworkCore;
using SmartLife.Properties;

namespace SmartLife;

public class Program
{
	public static void Main(string[] args)
	{
		var builder = WebApplication.CreateBuilder(args);
		
		builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite("Data Source=StudentsCollection.db"));
		
		builder.Services.AddEndpointsApiExplorer();
		builder.Services.AddSwaggerGen();
		
		var app = builder.Build();

		if (app.Environment.IsDevelopment())
		{
			app.UseSwagger();
			app.UseSwaggerUI();
		}
		
		app.UseHttpsRedirection();
		app.Run();
	}
}