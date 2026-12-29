using Microsoft.AspNetCore.Mvc;
using PlayerManagement.Application.Queries;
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
	}
}
