using TourManagement.Common;
using TourManagement.Application.Commands;
using TourManagement.Application.Repository;
using TourManagement.Domain.TournamentAggregate;

namespace TourManagement.Application.Handlers
{
	public interface ITournamentCommandHandler
	{
		Task<Result<Guid>> HandleAddTournamentCommandAsync(AddTournamentCommand command);
		Task<Result> HandleUpdateTournamentCommandAsync(UpdateTournamentCommand command);
		Task<Result> HandleSetTournamentActiveCommandAsync(SetTournamentActiveCommand command);
	}

	public class TournamentCommandHandler(IUnitOfWork uow) : ITournamentCommandHandler
	{
		private readonly IUnitOfWork _uow = uow;

		public async Task<Result<Guid>> HandleAddTournamentCommandAsync(AddTournamentCommand command)
		{
			var id = Guid.NewGuid();

			var tournament = Tournament.Create(id, command.Title, command.Location, command.Level, command.Surface,
				command.MensSingles, command.WomensSingles, command.MensDoubles, command.WomensDoubles,
				command.MixedDoubles);

			await _uow.TournamentRepository.AddAsync(tournament);

			var saveResult = await _uow.SaveChangesAsync();
			if (saveResult.IsFailure) return Result<Guid>.Failure(ErrorCode.FailedToSaveChanges);

			return Result<Guid>.Success(id);
		}

		public async Task<Result> HandleUpdateTournamentCommandAsync(UpdateTournamentCommand command)
		{
			var tournament = await _uow.TournamentRepository.GetByIdAsync(command.Id);
			if (tournament == null)
				return Result.Failure(ErrorCode.NotFound, $"Tournament with Id {command.Id} not found.");

			tournament.AmendDetails(command.Title, command.Location, command.Level, command.Surface,
				command.MensSingles, command.WomensSingles, command.MensDoubles, command.WomensDoubles,
				command.MixedDoubles);

			var saveResult = await _uow.SaveChangesAsync();
			if (saveResult.IsFailure) return Result.Failure(ErrorCode.FailedToSaveChanges);

			return Result.Success();
		}

		public async Task<Result> HandleSetTournamentActiveCommandAsync(SetTournamentActiveCommand command)
		{
			var tournament = await _uow.TournamentRepository.GetByIdAsync(command.Id);
			if (tournament == null)
				return Result.Failure(ErrorCode.NotFound, $"Tournament with Id {command.Id} not found.");

			if (command.IsActive)
				tournament.SetActive();
			else
				tournament.SetDeactive();

			var saveResult = await _uow.SaveChangesAsync();
			if (saveResult.IsFailure) return Result.Failure(ErrorCode.FailedToSaveChanges);

			return Result.Success();
		}
	}
}
