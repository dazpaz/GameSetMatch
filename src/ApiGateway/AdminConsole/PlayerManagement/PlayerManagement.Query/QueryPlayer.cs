using Common.FunctionalExtensions;
using PlayerManagement.Application.Queries;
using PlayerManagement.Common;
using PlayerManagement.Contract;

namespace PlayerManagement.Query
{
	public class QueryPlayer : IQueryPlayer
	{
		public Task<Result<PlayerDto[]>> GetAllPlayersAsync()
		{
			return Task.FromResult(Result<PlayerDto[]>.Success(GetHardCodedPlayers()));
		}

		public Task<Result<PlayerDto[]>> GetPlayersByGenderAsync(Gender gender)
		{
			var players = GetHardCodedPlayers().Where(player => player.Gender == gender).ToArray();
			return Task.FromResult(Result<PlayerDto[]>.Success(players));
		}

		public Task<Result<PlayerDto?>> GetPlayerByIdAsync(Guid playerId)
		{
			var player = GetHardCodedPlayers().FirstOrDefault(player => player.PlayerId == playerId);
			return Task.FromResult(Result<PlayerDto?>.Success(player));
		}

		public static PlayerDto[] GetHardCodedPlayers()
		{
			return
			[
				new PlayerDto { PlayerId = Guid.Parse("00000000-0000-0000-0000-000000000001"), FirstName = "Alex", LastName = "Morgan",
					Plays = Plays.RightHanded, Gender = Gender.Male, SinglesRank = 1, SinglesRankPoints = 10000 },
				new PlayerDto { PlayerId = Guid.Parse("00000000-0000-0000-0000-000000000002"), FirstName = "Jamie", LastName = "Taylor",
					Plays = Plays.LeftHanded, Gender = Gender.Male, SinglesRank = 2, SinglesRankPoints = 9000 },
				new PlayerDto { PlayerId = Guid.Parse("00000000-0000-0000-0000-000000000003"), FirstName = "Sam", LastName = "Carter",
					Plays = Plays.RightHanded, Gender = Gender.Male, SinglesRank = 3, SinglesRankPoints = 8000 },
				new PlayerDto { PlayerId = Guid.Parse("00000000-0000-0000-0000-000000000004"), FirstName = "Jordan", LastName = "Reed",
					Plays = Plays.RightHanded, Gender = Gender.Male, SinglesRank = 4, SinglesRankPoints = 7000 },
				new PlayerDto { PlayerId = Guid.Parse("00000000-0000-0000-0000-000000000005"), FirstName = "Casey", LastName = "Parker",
					Plays = Plays.LeftHanded, Gender = Gender.Male, SinglesRank = 5, SinglesRankPoints = 6000 },
				new PlayerDto { PlayerId = Guid.Parse("00000000-0000-0000-0000-000000000006"), FirstName = "Robin", LastName = "Hayes",
					Plays = Plays.RightHanded, Gender = Gender.Female, SinglesRank = 6, SinglesRankPoints = 5000 },
				new PlayerDto { PlayerId = Guid.Parse("00000000-0000-0000-0000-000000000007"), FirstName = "Avery", LastName = "Brooks",
					Plays = Plays.RightHanded, Gender = Gender.Female, SinglesRank = 7, SinglesRankPoints = 4000 },
				new PlayerDto { PlayerId = Guid.Parse("00000000-0000-0000-0000-000000000008"), FirstName = "Morgan", LastName = "Ellis",
					Plays = Plays.LeftHanded, Gender = Gender.Female, SinglesRank = 8, SinglesRankPoints = 3000 },
				new PlayerDto { PlayerId = Guid.Parse("00000000-0000-0000-0000-000000000009"), FirstName = "Riley", LastName = "Foster",
					Plays = Plays.RightHanded, Gender = Gender.Female, SinglesRank = 9, SinglesRankPoints = 2000 },
				new PlayerDto { PlayerId = Guid.Parse("00000000-0000-0000-0000-000000000010"), FirstName = "Quinn", LastName = "Bennett",
					Plays = Plays.RightHanded, Gender = Gender.Female, SinglesRank = 10, SinglesRankPoints = 1000 }
			];
		}
	}
}
