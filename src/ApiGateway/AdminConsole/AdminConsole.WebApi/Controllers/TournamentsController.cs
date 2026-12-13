using Microsoft.AspNetCore.Mvc;
using TourManagement.Application.Commands;
using TourManagement.Application.Handlers;
using TourManagement.Application.Queries;
using TourManagement.Common;
using TourManagement.Contract;

namespace AdminConsole.WebApi.Controllers
{
	[ApiController]
	[Route("[controller]")]
	public class TournamentsController(ITournamentCommandHandler tournamentCommandHandler,
		IQueryTournament queryTournament) : ControllerBase
	{
		private readonly ITournamentCommandHandler _tournamentCommandHandler = tournamentCommandHandler;
		private readonly IQueryTournament _queryTournament = queryTournament;

		[HttpGet(Name = "GetTournaments")]
		public async Task<ActionResult<IEnumerable<TournamentDto>>> GetTournaments()
		{
			var result = await _queryTournament.GetAllTournamentsAsync();

			if (result.IsFailure) return StatusCode(StatusCodes.Status500InternalServerError, result.Error);

			return Ok(result.Value);
		}

		[HttpGet("{id}", Name = "GetTournament")]
		public async Task<ActionResult<TournamentDto>> GetTournament(Guid id)
		{
			var result = await _queryTournament.GetTournamentByIdAsync(id);

			if (result.IsFailure) return StatusCode(StatusCodes.Status500InternalServerError, result.Error);
			if (result.Value == null) return NotFound();

			return Ok(result.Value);
		}

		[HttpPost(Name = "AddTournament")]
		public async Task<IActionResult> AddTournament(AddTournamentDto addTournamentDto)
		{
			var command = AddTournamentCommand.CreateFromDto(addTournamentDto);
			if (command.IsFailure) return BadRequest(command.ErrorMessage);

			var result = await _tournamentCommandHandler.HandleAddTournamentCommandAsync(command.Value);

			if (result.IsFailure) return StatusCode(StatusCodes.Status500InternalServerError, result.Error);

			return CreatedAtAction(nameof(GetTournament), new { id = result.Value }, null);
		}

		[HttpPut("{id}", Name = "UpdateTournament")]
		public async Task<IActionResult> UpdateTournament(Guid id, UpdateTournamentDto updateTournamentDto)
		{
			var command = UpdateTournamentCommand.CreateFromDto(id, updateTournamentDto);
			if (command.IsFailure) return BadRequest(command.ErrorMessage);

			var result = await _tournamentCommandHandler.HandleUpdateTournamentCommandAsync(command.Value);

			if (result.IsFailure)
				return result.Error == ErrorCode.NotFound
					? NotFound()
					: StatusCode(StatusCodes.Status500InternalServerError, result.Error);

			return NoContent();
		}

		[HttpPatch("{id}/active", Name = "SetTournamentActive")]
		public async Task<IActionResult> SetTournamentActive(Guid id, SetTournamentActiveDto setTournamentActiveDto)
		{
			var command = SetTournamentActiveCommand.CreateFromDto(id, setTournamentActiveDto);
			if (command.IsFailure) return BadRequest(command.ErrorMessage);

			var result = await _tournamentCommandHandler.HandleSetTournamentActiveCommandAsync(command.Value);

			if (result.IsFailure)
				return result.Error == ErrorCode.NotFound
					? NotFound()
					: StatusCode(StatusCodes.Status500InternalServerError, result.Error);

			return NoContent();
		}
	}
}
