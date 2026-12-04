using Dapper;
using System.Data.Common;
using TourManagement.Common;
using TourManagement.Application.Queries;
using TourManagement.Contract;

namespace TourManagement.Query
{
	public class QueryTournament(IDbConnectionFactory connectionFactory) : IQueryTournament
	{
		private const string SelectColumns =
			"SELECT Id AS TournamentId, Title, Location, Level, Surface, MensSingles, WomensSingles, " +
			"MensDoubles, WomensDoubles, MixedDoubles, IsActive FROM Tournaments";

		public Result<TournamentDto[]> GetAllTournaments()
		{
			try
			{
				using var connection = connectionFactory.Create();
				var tournaments = connection.Query<TournamentDto>(SelectColumns).ToArray();

				return Result<TournamentDto[]>.Success(tournaments);
			}
			catch (DbException)
			{
				return Result<TournamentDto[]>.Failure(ErrorCode.DatabaseConnectionFailed);
			}
		}

		public Result<TournamentDto?> GetTournamentById(Guid tournamentId)
		{
			try
			{
				using var connection = connectionFactory.Create();
				var tournament = connection.QuerySingleOrDefault<TournamentDto>(
					SelectColumns + " WHERE Id = @tournamentId", new { tournamentId });

				return Result<TournamentDto?>.Success(tournament);
			}
			catch (DbException)
			{
				return Result<TournamentDto?>.Failure(ErrorCode.DatabaseConnectionFailed);
			}
		}
	}
}