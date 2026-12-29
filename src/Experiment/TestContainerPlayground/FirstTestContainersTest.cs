using DotNet.Testcontainers.Builders;
using System.Diagnostics;

namespace TestContainerPlayground
{
	public class FirstTestContainersTest(TestContainersFixture testContainersFixture)
		: IClassFixture<TestContainersFixture>
	{
		private readonly TestContainersFixture _testContainersFixture = testContainersFixture;

		[Fact]
		public async Task Test1()
		{
			// Create a new instance of a container.
			var container = new ContainerBuilder("testcontainers/helloworld:1.3.0")
				.WithPortBinding(8080, true)
				.WithWaitStrategy(Wait.ForUnixContainer().UntilHttpRequestIsSucceeded(r => r.ForPort(8080)))
				.Build();

			// Start the container.
			await container.StartAsync(TestContext.Current.CancellationToken);

			using var httpClient = new HttpClient();

			var requestUri = new UriBuilder(Uri.UriSchemeHttp, container.Hostname, container.GetMappedPublicPort(8080), "uuid").Uri;

			// Send an HTTP GET request to the specified URI and retrieve the response as a string.
			var guid = await httpClient.GetStringAsync(requestUri, TestContext.Current.CancellationToken);

			// Ensure that the retrieved UUID is a valid GUID.
			Assert.NotEqual(Guid.Empty, Guid.Parse(guid));
		}
	}

	public class TestContainersFixture : IAsyncLifetime
	{
		public ValueTask DisposeAsync()
		{
			GC.SuppressFinalize(this);
			return ValueTask.CompletedTask;
		}

		public ValueTask InitializeAsync()
		{
			return ValueTask.CompletedTask;
		}
	}
}
