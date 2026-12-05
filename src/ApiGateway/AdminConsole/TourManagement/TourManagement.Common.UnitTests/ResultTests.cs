namespace TourManagement.Common.UnitTests
{
	public class ResultTests
	{
		[Fact]
		public void Success_ReturnsSuccessfulResult()
		{
			var result = Result.Success();

			Assert.True(result.IsSuccess);
			Assert.False(result.IsFailure);
			Assert.Equal(ErrorCode.None, result.Error);
			Assert.Equal(string.Empty, result.ErrorMessage);
		}

		[Fact]
		public void Failure_WithErrorCode_UsesErrorCodeNameAsMessage()
		{
			var result = Result.Failure(ErrorCode.NotFound);

			Assert.True(result.IsFailure);
			Assert.False(result.IsSuccess);
			Assert.Equal(ErrorCode.NotFound, result.Error);
			Assert.Equal("NotFound", result.ErrorMessage);
		}

		[Fact]
		public void Failure_WithErrorCodeAndMessage_UsesMessage()
		{
			var result = Result.Failure(ErrorCode.ValidationFailed, "Bad input");

			Assert.True(result.IsFailure);
			Assert.Equal(ErrorCode.ValidationFailed, result.Error);
			Assert.Equal("Bad input", result.ErrorMessage);
		}

		[Theory]
		[InlineData(null)]
		[InlineData("")]
		[InlineData("   ")]
		public void Failure_WithBlankMessage_UsesErrorCodeNameAsMessage(string? message)
		{
			var result = Result.Failure(ErrorCode.Unknown, message!);

			Assert.Equal("Unknown", result.ErrorMessage);
		}

		[Fact]
		public void Failure_WithNoneErrorCode_Throws()
		{
			Assert.Throws<InvalidOperationException>(() => Result.Failure(ErrorCode.None));
			Assert.Throws<InvalidOperationException>(() => Result.Failure(ErrorCode.None, "message"));
		}

		[Fact]
		public void Constructor_SuccessWithErrorCode_Throws()
		{
			var exception = Assert.Throws<InvalidOperationException>(
				() => new TestResult(true, ErrorCode.Unknown));

			Assert.Equal("A successful result cannot have an error code.", exception.Message);
		}

		private sealed class TestResult : Result
		{
			public TestResult(bool isSuccess, ErrorCode error) : base(isSuccess, error, string.Empty)
			{
			}
		}

		[Fact]
		public void GenericSuccess_ReturnsValue()
		{
			var result = Result<int>.Success(42);

			Assert.True(result.IsSuccess);
			Assert.Equal(42, result.Value);
			Assert.Equal(ErrorCode.None, result.Error);
			Assert.Equal(string.Empty, result.ErrorMessage);
		}

		[Fact]
		public void GenericFailure_WithErrorCode_HasDefaultValue()
		{
			var result = Result<string>.Failure(ErrorCode.DatabaseQueryFailed);

			Assert.True(result.IsFailure);
			Assert.Null(result.Value);
			Assert.Equal(ErrorCode.DatabaseQueryFailed, result.Error);
			Assert.Equal("DatabaseQueryFailed", result.ErrorMessage);
		}

		[Fact]
		public void GenericFailure_WithErrorCodeAndMessage_UsesMessage()
		{
			var result = Result<int>.Failure(ErrorCode.FailedToSaveChanges, "Save failed");

			Assert.True(result.IsFailure);
			Assert.Equal(0, result.Value);
			Assert.Equal("Save failed", result.ErrorMessage);
		}

		[Fact]
		public void GenericFailure_WithNoneErrorCode_Throws()
		{
			Assert.Throws<InvalidOperationException>(() => Result<int>.Failure(ErrorCode.None));
		}

		[Fact]
		public void GenericResult_ImplementsIResult()
		{
			Result<int> result = Result<int>.Success(5);

			Assert.True(result.IsSuccess);
			Assert.Equal(5, result.Value);
		}
	}
}
