using Microsoft.AspNetCore.Mvc;
using PlayerManagement.Application.Queries;
using PlayerManagement.Common;
using PlayerManagement.Contract;

namespace AdminConsole.WebApi.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class PlayersController(IQueryPlayer queryPlayer) : ControllerBase
	{
		private readonly IQueryPlayer _queryPlayer = queryPlayer;

		[HttpGet(Name = "GetPlayers")]
		public async Task<ActionResult<IEnumerable<PlayerDto>>> GetPlayers()
		{
			var result = await _queryPlayer.GetAllPlayersAsync();

			if (result.IsFailure) return StatusCode(StatusCodes.Status500InternalServerError, result.Error);

			return Ok(result.Value);
		}

		[HttpGet("gender/{gender}", Name = "GetPlayersByGender")]
		public async Task<ActionResult<IEnumerable<PlayerDto>>> GetPlayersByGender	(Gender gender)
		{
			var result = await _queryPlayer.GetPlayersByGenderAsync(gender);

			if (result.IsFailure) return StatusCode(StatusCodes.Status500InternalServerError, result.Error);

			return Ok(result.Value);
		}

		[HttpGet("{id}", Name = "GetPlayer")]
		public async Task<ActionResult<PlayerDto>> GetPlayer(Guid id)
		{
			var result = await _queryPlayer.GetPlayerByIdAsync(id);

			if (result.IsFailure) return StatusCode(StatusCodes.Status500InternalServerError, result.Error);
			if (result.Value == null) return NotFound();

			return Ok(result.Value);
		}
	}
}
