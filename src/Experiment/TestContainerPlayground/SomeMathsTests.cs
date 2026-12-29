namespace TestContainerPlayground
{
	public class SomeMathsTests : IClassFixture<SomeMathsTestsFixture>, IAsyncLifetime
	{
		public SomeMathsTests(SomeMathsTestsFixture fixture)
		{
		}

		// run before each test
		public ValueTask InitializeAsync()
		{
			Console.WriteLine("DazPaz - SomeMathsTests.InitializeAsync");
			var context = TestContext.Current;

			Console.WriteLine($"   Test: {context.Test?.TestDisplayName}");
			return ValueTask.CompletedTask;
		}

		// run after each test
		public ValueTask DisposeAsync()
		{
			Console.WriteLine("DazPaz - SomeMathsTests.DisposeAsync");
			return ValueTask.CompletedTask;
		}

		[Fact]
		public void PassingTest()
		{
			Console.WriteLine("DazPaz - SomeMathsTests.PassingTest");
			Assert.Equal(4, Add(2, 2));
		}

		[Theory]
		[InlineData(3, true)]
		[InlineData(5, true)]
		[InlineData(6, false)]
		public void MyFirstTheory(int value, bool expectedOdd)
		{
			Console.WriteLine($"DazPaz - SomeMathsTests.MyFirstTheory: value={value}");
			Assert.Equal(expectedOdd, IsOdd(value));
		}

		static bool IsOdd(int value)
		{
			return value % 2 == 1;
		}

		static int Add(int x, int y)
		{
			return x + y;
		}
	}

	public class SomeMathsTestsFixture : IAsyncLifetime
	{
		// run before all tests in SomeMathsTests
		public ValueTask InitializeAsync()
		{
			Console.WriteLine("DazPaz - SomeMathsTestsFixture.InitializeAsync");
			return ValueTask.CompletedTask;
		}

		// run after all tests in SomeMathsTests
		public ValueTask DisposeAsync()
		{
			Console.WriteLine("DazPaz - SomeMathsTestsFixture.DisposeAsync");
			return ValueTask.CompletedTask;
		}
	}
}
