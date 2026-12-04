using System.Data;

namespace TourManagement.Query
{
	public interface IDbConnectionFactory
	{
		IDbConnection Create();
	}
}
