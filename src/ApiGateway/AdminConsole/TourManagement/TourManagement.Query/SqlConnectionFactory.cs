using System.Data;
using Microsoft.Data.SqlClient;

namespace TourManagement.Query
{
	public class SqlConnectionFactory(string connectionString) : IDbConnectionFactory
	{
		public IDbConnection Create() => new SqlConnection(connectionString);
	}
}
