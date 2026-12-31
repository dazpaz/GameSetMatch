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
				new PlayerDto { PlayerId = Guid.Parse("00000000-0000-0000-0000-000000000001"), FirstName = "Roger", LastName = "Federer",
					Plays = Plays.RightHanded, Gender = Gender.Male, SinglesRank = 1, SinglesRankPoints = 12000 },
				new PlayerDto { PlayerId = Guid.Parse("00000000-0000-0000-0000-000000000002"), FirstName = "Rafael", LastName = "Nadal",
					Plays = Plays.LeftHanded, Gender = Gender.Male, SinglesRank = 2, SinglesRankPoints = 10000 },
				new PlayerDto { PlayerId = Guid.Parse("00000000-0000-0000-0000-000000000003"), FirstName = "Novak", LastName = "Djokovic",
					Plays = Plays.RightHanded, Gender = Gender.Male, SinglesRank = 3, SinglesRankPoints = 9000 },
				new PlayerDto { PlayerId = Guid.Parse("00000000-0000-0000-0000-000000000004"), FirstName = "Serena", LastName = "Williams",
					Plays = Plays.RightHanded, Gender = Gender.Female, SinglesRank = 1, SinglesRankPoints = 8500 },
				new PlayerDto { PlayerId = Guid.Parse("00000000-0000-0000-0000-000000000005"), FirstName = "Venus", LastName = "Williams",
					Plays = Plays.RightHanded, Gender = Gender.Female, SinglesRank = 2, SinglesRankPoints = 8000 },
				new PlayerDto { PlayerId = Guid.Parse("00000000-0000-0000-0000-000000000006"), FirstName = "Andy", LastName = "Murray",
					Plays = Plays.RightHanded, Gender = Gender.Male, SinglesRank = 4, SinglesRankPoints = 7500 },
				new PlayerDto { PlayerId = Guid.Parse("00000000-0000-0000-0000-000000000007"), FirstName = "Simona", LastName = "Halep",
					Plays = Plays.RightHanded, Gender = Gender.Female, SinglesRank = 3, SinglesRankPoints = 7000 },
				new PlayerDto { PlayerId = Guid.Parse("00000000-0000-0000-0000-000000000008"), FirstName = "Naomi", LastName = "Osaka",
					Plays = Plays.RightHanded, Gender = Gender.Female, SinglesRank = 4, SinglesRankPoints = 6500 },
				new PlayerDto { PlayerId = Guid.Parse("00000000-0000-0000-0000-000000000009"), FirstName = "Bianca", LastName = "Andreescu",
					Plays = Plays.RightHanded, Gender = Gender.Female, SinglesRank = 5, SinglesRankPoints = 6000 },
				new PlayerDto { PlayerId = Guid.Parse("00000000-0000-0000-0000-000000000010"), FirstName = "Ashleigh", LastName = "Barty",
					Plays = Plays.RightHanded, Gender = Gender.Female, SinglesRank = 6, SinglesRankPoints = 5500 }
			];
		}
	}
}
