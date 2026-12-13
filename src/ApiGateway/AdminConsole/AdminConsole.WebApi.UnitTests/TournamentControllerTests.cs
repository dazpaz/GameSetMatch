using System.Data.Common;
using AdminConsole.WebApi.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using TourManagement.Application.Handlers;
using TourManagement.Application.Repository;
using TourManagement.Common;
using TourManagement.Contract;
using TourManagement.Domain.TournamentAggregate;
using TourManagement.Query;

namespace AdminConsole.WebApi.UnitTests
{
	public class TournamentControllerTests
	{
		private sealed class TestDbException(string message) : DbException(message);

		[Fact]
		public async Task GetTournaments_WhenConnectionFactoryThrowsDbException_Returns500WithDatabaseQueryFailed()
		{
			var connectionFactory = Substitute.For<IDbConnectionFactory>();
			connectionFactory.Create().Returns(_ => throw new TestDbException("Cannot connect"));
			var controller = CreateController(connectionFactory);

			var actionResult = await controller.GetTournaments();

			var objectResult = Assert.IsType<ObjectResult>(actionResult.Result);
			Assert.Equal(StatusCodes.Status500InternalServerError, objectResult.StatusCode);
			Assert.Equal(ErrorCode.DatabaseQueryFailed, objectResult.Value);
		}

		[Fact]
		public async Task GetTournaments_WhenConnectionFactoryThrowsDbException_AttemptsToCreateConnection()
		{
			var connectionFactory = Substitute.For<IDbConnectionFactory>();
			connectionFactory.Create().Returns(_ => throw new TestDbException("Cannot connect"));
			var controller = CreateController(connectionFactory);

			await controller.GetTournaments();

			connectionFactory.Received(1).Create();
		}

		[Fact]
		public async Task GetTournament_WhenConnectionFactoryThrowsDbException_Returns500WithDatabaseQueryFailed()
		{
			var connectionFactory = Substitute.For<IDbConnectionFactory>();
			connectionFactory.Create().Returns(_ => throw new TestDbException("Cannot connect"));
			var controller = CreateController(connectionFactory);

			var actionResult = await controller.GetTournament(Guid.NewGuid());

			var objectResult = Assert.IsType<ObjectResult>(actionResult.Result);
			Assert.Equal(StatusCodes.Status500InternalServerError, objectResult.StatusCode);
			Assert.Equal(ErrorCode.DatabaseQueryFailed, objectResult.Value);
		}

		[Fact]
		public async Task GetTournament_WhenConnectionFactoryThrowsDbException_AttemptsToCreateConnection()
		{
			var connectionFactory = Substitute.For<IDbConnectionFactory>();
			connectionFactory.Create().Returns(_ => throw new TestDbException("Cannot connect"));
			var controller = CreateController(connectionFactory);

			await controller.GetTournament(Guid.NewGuid());

			connectionFactory.Received(1).Create();
		}

		[Fact]
		public async Task AddTournament_WhenSaveChangesFails_Returns500WithFailedToSaveChanges()
		{
			var unitOfWork = CreateFailingUnitOfWork();
			var controller = CreateController(unitOfWork);

			var actionResult = await controller.AddTournament(CreateValidAddTournamentDto());

			var objectResult = Assert.IsType<ObjectResult>(actionResult);
			Assert.Equal(StatusCodes.Status500InternalServerError, objectResult.StatusCode);
			Assert.Equal(ErrorCode.FailedToSaveChanges, objectResult.Value);
		}

		[Fact]
		public async Task AddTournament_WhenSaveChangesFails_AddsTournamentAndAttemptsSaveOnce()
		{
			var unitOfWork = CreateFailingUnitOfWork();
			var controller = CreateController(unitOfWork);

			await controller.AddTournament(CreateValidAddTournamentDto());

			await unitOfWork.TournamentRepository.Received(1).AddAsync(Arg.Any<Tournament>());
			await unitOfWork.Received(1).SaveChangesAsync();
		}

		[Fact]
		public async Task UpdateTournament_WhenSaveChangesFails_Returns500WithFailedToSaveChanges()
		{
			var id = Guid.NewGuid();
			var unitOfWork = CreateFailingUnitOfWork();
			unitOfWork.TournamentRepository.GetByIdAsync(id).Returns(CreateExistingTournament(id));
			var controller = CreateController(unitOfWork);

			var actionResult = await controller.UpdateTournament(id, CreateValidUpdateTournamentDto());

			var objectResult = Assert.IsType<ObjectResult>(actionResult);
			Assert.Equal(StatusCodes.Status500InternalServerError, objectResult.StatusCode);
			Assert.Equal(ErrorCode.FailedToSaveChanges, objectResult.Value);
		}

		[Fact]
		public async Task UpdateTournament_WhenSaveChangesFails_AttemptsSaveOnce()
		{
			var id = Guid.NewGuid();
			var unitOfWork = CreateFailingUnitOfWork();
			unitOfWork.TournamentRepository.GetByIdAsync(id).Returns(CreateExistingTournament(id));
			var controller = CreateController(unitOfWork);

			await controller.UpdateTournament(id, CreateValidUpdateTournamentDto());

			await unitOfWork.Received(1).SaveChangesAsync();
		}

		[Theory]
		[InlineData(true)]
		[InlineData(false)]
		public async Task SetTournamentActive_WhenSaveChangesFails_Returns500WithFailedToSaveChanges(bool isActive)
		{
			var id = Guid.NewGuid();
			var unitOfWork = CreateFailingUnitOfWork();
			unitOfWork.TournamentRepository.GetByIdAsync(id).Returns(CreateExistingTournament(id));
			var controller = CreateController(unitOfWork);

			var actionResult = await controller.SetTournamentActive(id, new SetTournamentActiveDto { IsActive = isActive });

			var objectResult = Assert.IsType<ObjectResult>(actionResult);
			Assert.Equal(StatusCodes.Status500InternalServerError, objectResult.StatusCode);
			Assert.Equal(ErrorCode.FailedToSaveChanges, objectResult.Value);
		}

		[Fact]
		public async Task SetTournamentActive_WhenSaveChangesFails_AttemptsSaveOnce()
		{
			var id = Guid.NewGuid();
			var unitOfWork = CreateFailingUnitOfWork();
			unitOfWork.TournamentRepository.GetByIdAsync(id).Returns(CreateExistingTournament(id));
			var controller = CreateController(unitOfWork);

			await controller.SetTournamentActive(id, new SetTournamentActiveDto { IsActive = true });

			await unitOfWork.Received(1).SaveChangesAsync();
		}

		private static TournamentsController CreateController(IDbConnectionFactory connectionFactory)
		{
			var queryTournament = new QueryTournament(connectionFactory);
			var commandHandler = new TournamentCommandHandler(Substitute.For<IUnitOfWork>());
			return new TournamentsController(commandHandler, queryTournament);
		}

		private static TournamentsController CreateController(IUnitOfWork unitOfWork)
		{
			var queryTournament = new QueryTournament(Substitute.For<IDbConnectionFactory>());
			var commandHandler = new TournamentCommandHandler(unitOfWork);
			return new TournamentsController(commandHandler, queryTournament);
		}

		private static IUnitOfWork CreateFailingUnitOfWork()
		{
			var unitOfWork = Substitute.For<IUnitOfWork>();
			unitOfWork.SaveChangesAsync().Returns(Result<int>.Failure(ErrorCode.FailedToSaveChanges));
			return unitOfWork;
		}

		private static Tournament CreateExistingTournament(Guid id) =>
			Tournament.Create(id, "Existing Open", "Paris", TournamentLevel.Gsm500, Surface.Clay,
				true, true, true, true, true);

		private static UpdateTournamentDto CreateValidUpdateTournamentDto() => new()
		{
			Title = "Updated Open",
			Location = "Rome",
			Level = TournamentLevel.Gsm1000,
			Surface = Surface.Hard,
			MensSingles = true,
			WomensSingles = true,
			MensDoubles = true,
			WomensDoubles = true,
			MixedDoubles = true
		};

		private static AddTournamentDto CreateValidAddTournamentDto() => new()
		{
			Title = "Test Open",
			Location = "London",
			Level = TournamentLevel.Gsm250,
			Surface = Surface.Grass,
			MensSingles = true,
			WomensSingles = true,
			MensDoubles = true,
			WomensDoubles = true,
			MixedDoubles = true
		};
	}
}
