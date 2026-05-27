using System.Data.SqlClient;

namespace ShootAndKrol.Data
{
    public class Db
    {
        public SqlConnection Connection;

        public Db()
        {
            Connection = new SqlConnection(
                "Data Source=localhost\\SQLEXPRESS;Initial Catalog=Biblia;Integrated Security=True"
            );
        }

        public void Open()
        {
            if (Connection.State == System.Data.ConnectionState.Closed)
                Connection.Open();
        }

        public void Close()
        {
            if (Connection.State == System.Data.ConnectionState.Open)
                Connection.Close();
        }
    }
}