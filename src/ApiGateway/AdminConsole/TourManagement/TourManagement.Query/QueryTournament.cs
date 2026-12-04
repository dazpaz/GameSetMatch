using Dapper;
using Microsoft.Data.SqlClient;
using TourManagement.Common;
using TourManagement.Application.Queries;
using TourManagement.Contract;

namespace TourManagement.Query
{
	public class QueryTournament(string connectionString) : IQueryTournament
	{
		private const string SelectColumns =
			"SELECT Id AS TournamentId, Title, Location, Level, Surface, MensSingles, WomensSingles, " +
			"MensDoubles, WomensDoubles, MixedDoubles, IsActive FROM Tournaments";

		public Result<TournamentDto[]> GetAllTournaments()
		{
			var result = GetSqlConnection();
			if (result.IsFailure) return Result<TournamentDto[]>.Failure(result.Error);

			using var connection = result.Value;
			var tournaments = connection.Query<TournamentDto>(SelectColumns).ToArray();

			return Result<TournamentDto[]>.Success(tournaments);
		}

		public Result<TournamentDto?> GetTournamentById(Guid tournamentId)
		{
			var result = GetSqlConnection();
			if (result.IsFailure) return Result<TournamentDto?>.Failure(result.Error);

			using var connection = result.Value;
			var tournament = connection.QuerySingleOrDefault<TournamentDto>(
				SelectColumns + " WHERE Id = @tournamentId", new { tournamentId });

			return Result<TournamentDto?>.Success(tournament);
		}

		private Result<SqlConnection> GetSqlConnection()
		{
			try
			{
				var connection = new SqlConnection(connectionString);
				return Result<SqlConnection>.Success(connection);
			}
			catch (Exception)
			{
				return Result<SqlConnection>.Failure(ErrorCode.DatabaseConnectionFailed);
			}
		}
	}
}