using Common.FunctionalExtensions;
using PlayerManagement.Common;
using PlayerManagement.Contract;

namespace PlayerManagement.Application.Queries
{
	public interface IQueryPlayer
	{
		public Task<Result<PlayerDto[]>> GetAllPlayersAsync();
		public Task<Result<PlayerDto[]>> GetPlayersByGenderAsync(Gender gender);
		public Task<Result<PlayerDto?>> GetPlayerByIdAsync(Guid playerId);
	}
}
