using System.Data.Common;
using AdminConsole.WebApi.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using TourManagement.Application.Handlers;
using TourManagement.Application.Repository;
using TourManagement.Common;
using TourManagement.Query;

namespace AdminConsole.WebApi.UnitTests
{
	public class TournamentControllerTests
	{
		private sealed class TestDbException(string message) : DbException(message);

		private static TournamentsController CreateController(IDbConnectionFactory connectionFactory)
		{
			var queryTournament = new QueryTournament(connectionFactory);
			var commandHandler = new TournamentCommandHandler(Substitute.For<IUnitOfWork>());
			return new TournamentsController(commandHandler, queryTournament);
		}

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
	}
}
