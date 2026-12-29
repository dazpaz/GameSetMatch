using PlayerManagement.Common;

namespace PlayerManagement.Contract
{
	public class PlayerDto
	{
		public Guid PlayerId { get; set; }
		public string FirstName { get; set; } = string.Empty;
		public string LastName { get; set; } = string.Empty;
		public Plays Plays { get; set; }
		public Gender Gender { get; set; }
		public int SinglesRank { get; set; }
		public int SinglesRankPoints { get; set; }
	}
}
