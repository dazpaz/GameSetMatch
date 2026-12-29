
using PlayerManagement.Application.Queries;
using PlayerManagement.Query;
using TourManagement.Application.Handlers;
using TourManagement.Application.Queries;
using TourManagement.Data;
using TourManagement.Query;

namespace AdminConsole.WebApi
{
	public class Program
	{
		public static void Main(string[] args)
		{
			var builder = WebApplication.CreateBuilder(args);

			var connectionString = builder.Configuration.GetConnectionString("TourManagementDatabase");
			if (string.IsNullOrEmpty(connectionString))
			{
				throw new InvalidOperationException("Connection string 'TourManagementDatabase' not found.");
			}

			// Add services to the container.
			builder.Services.AddScoped<ITournamentCommandHandler, TournamentCommandHandler>();
			builder.Services.AddScoped<IQueryTournament>(_ => new QueryTournament(new SqlConnectionFactory(connectionString)));
			builder.Services.AddScoped<IQueryPlayer, QueryPlayer>();
			builder.Services.AddTourManagementData(connectionString);

			builder.Services.AddControllers();

			// Allow cross-origin requests from Angular dev server
			builder.Services.AddCors(options =>
			{
				options.AddPolicy("AllowAdminConsole", policy =>
					policy.WithOrigins("http://localhost:4200")
						.AllowAnyHeader()
						.AllowAnyMethod());
			});

			// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
			builder.Services.AddOpenApi();

			var app = builder.Build();
			
			// Configure the HTTP request pipeline.
			if (app.Environment.IsDevelopment())
			{
				app.MapOpenApi();
				app.UseSwaggerUI(options =>
				{
					options.SwaggerEndpoint("/openapi/v1.json", "AdminConsole API v1");
				});
			} 

			// Enable CORS policy for requests from the Angular dev server
			app.UseCors("AllowAdminConsole");

			app.UseHttpsRedirection();

			app.UseAuthorization();

			app.MapControllers();

			app.Run();
		}
	}
}
