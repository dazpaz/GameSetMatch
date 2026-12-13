using TourManagement.Common;
using TourManagement.Contract;

namespace TourManagement.Application.Queries
{
	public interface IQueryTournament
	{
		public Task<Result<TournamentDto[]>> GetAllTournamentsAsync();

		public Task<Result<TournamentDto?>> GetTournamentByIdAsync(Guid tournamentId);
	}
}
