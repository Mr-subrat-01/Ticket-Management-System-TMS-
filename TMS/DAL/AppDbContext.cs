using Microsoft.Data.SqlClient;

namespace TMS.DAL
{
    public class AppDbContext
    {
        private readonly string conn;
        public AppDbContext(IConfiguration configuration)
        {
            conn = configuration.GetConnectionString("MyCon")!;
        }
        public SqlConnection Connect()
        {
            return new SqlConnection(conn);
        }
    }
}
