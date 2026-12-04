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
		public void GetTournaments_WhenConnectionFactoryThrowsDbException_Returns500WithDatabaseQueryFailed()
		{
			var connectionFactory = Substitute.For<IDbConnectionFactory>();
			connectionFactory.Create().Returns(_ => throw new TestDbException("Cannot connect"));
			var controller = CreateController(connectionFactory);

			var actionResult = controller.GetTournaments();

			var objectResult = Assert.IsType<ObjectResult>(actionResult.Result);
			Assert.Equal(StatusCodes.Status500InternalServerError, objectResult.StatusCode);
			Assert.Equal(ErrorCode.DatabaseQueryFailed, objectResult.Value);
		}

		[Fact]
		public void GetTournaments_WhenConnectionFactoryThrowsDbException_AttemptsToCreateConnection()
		{
			var connectionFactory = Substitute.For<IDbConnectionFactory>();
			connectionFactory.Create().Returns(_ => throw new TestDbException("Cannot connect"));
			var controller = CreateController(connectionFactory);

			controller.GetTournaments();

			connectionFactory.Received(1).Create();
		}

		[Fact]
		public void GetTournament_WhenConnectionFactoryThrowsDbException_Returns500WithDatabaseQueryFailed()
		{
			var connectionFactory = Substitute.For<IDbConnectionFactory>();
			connectionFactory.Create().Returns(_ => throw new TestDbException("Cannot connect"));
			var controller = CreateController(connectionFactory);

			var actionResult = controller.GetTournament(Guid.NewGuid());

			var objectResult = Assert.IsType<ObjectResult>(actionResult.Result);
			Assert.Equal(StatusCodes.Status500InternalServerError, objectResult.StatusCode);
			Assert.Equal(ErrorCode.DatabaseQueryFailed, objectResult.Value);
		}

		[Fact]
		public void GetTournament_WhenConnectionFactoryThrowsDbException_AttemptsToCreateConnection()
		{
			var connectionFactory = Substitute.For<IDbConnectionFactory>();
			connectionFactory.Create().Returns(_ => throw new TestDbException("Cannot connect"));
			var controller = CreateController(connectionFactory);

			controller.GetTournament(Guid.NewGuid());

			connectionFactory.Received(1).Create();
		}

		[Fact]
		public void AddTournament_WhenSaveChangesFails_Returns500WithFailedToSaveChanges()
		{
			var unitOfWork = CreateFailingUnitOfWork();
			var controller = CreateController(unitOfWork);

			var actionResult = controller.AddTournament(CreateValidAddTournamentDto());

			var objectResult = Assert.IsType<ObjectResult>(actionResult);
			Assert.Equal(StatusCodes.Status500InternalServerError, objectResult.StatusCode);
			Assert.Equal(ErrorCode.FailedToSaveChanges, objectResult.Value);
		}

		[Fact]
		public void AddTournament_WhenSaveChangesFails_AddsTournamentAndAttemptsSaveOnce()
		{
			var unitOfWork = CreateFailingUnitOfWork();
			var controller = CreateController(unitOfWork);

			controller.AddTournament(CreateValidAddTournamentDto());

			unitOfWork.TournamentRepository.Received(1).Add(Arg.Any<Tournament>());
			unitOfWork.Received(1).SaveChanges();
		}

		[Fact]
		public void UpdateTournament_WhenSaveChangesFails_Returns500WithFailedToSaveChanges()
		{
			var id = Guid.NewGuid();
			var unitOfWork = CreateFailingUnitOfWork();
			unitOfWork.TournamentRepository.GetById(id).Returns(CreateExistingTournament(id));
			var controller = CreateController(unitOfWork);

			var actionResult = controller.UpdateTournament(id, CreateValidUpdateTournamentDto());

			var objectResult = Assert.IsType<ObjectResult>(actionResult);
			Assert.Equal(StatusCodes.Status500InternalServerError, objectResult.StatusCode);
			Assert.Equal(ErrorCode.FailedToSaveChanges, objectResult.Value);
		}

		[Fact]
		public void UpdateTournament_WhenSaveChangesFails_AttemptsSaveOnce()
		{
			var id = Guid.NewGuid();
			var unitOfWork = CreateFailingUnitOfWork();
			unitOfWork.TournamentRepository.GetById(id).Returns(CreateExistingTournament(id));
			var controller = CreateController(unitOfWork);

			controller.UpdateTournament(id, CreateValidUpdateTournamentDto());

			unitOfWork.Received(1).SaveChanges();
		}

		[Theory]
		[InlineData(true)]
		[InlineData(false)]
		public void SetTournamentActive_WhenSaveChangesFails_Returns500WithFailedToSaveChanges(bool isActive)
		{
			var id = Guid.NewGuid();
			var unitOfWork = CreateFailingUnitOfWork();
			unitOfWork.TournamentRepository.GetById(id).Returns(CreateExistingTournament(id));
			var controller = CreateController(unitOfWork);

			var actionResult = controller.SetTournamentActive(id, new SetTournamentActiveDto { IsActive = isActive });

			var objectResult = Assert.IsType<ObjectResult>(actionResult);
			Assert.Equal(StatusCodes.Status500InternalServerError, objectResult.StatusCode);
			Assert.Equal(ErrorCode.FailedToSaveChanges, objectResult.Value);
		}

		[Fact]
		public void SetTournamentActive_WhenSaveChangesFails_AttemptsSaveOnce()
		{
			var id = Guid.NewGuid();
			var unitOfWork = CreateFailingUnitOfWork();
			unitOfWork.TournamentRepository.GetById(id).Returns(CreateExistingTournament(id));
			var controller = CreateController(unitOfWork);

			controller.SetTournamentActive(id, new SetTournamentActiveDto { IsActive = true });

			unitOfWork.Received(1).SaveChanges();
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
			unitOfWork.SaveChanges().Returns(Result<int>.Failure(ErrorCode.FailedToSaveChanges));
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
