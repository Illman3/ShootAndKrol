using System.Data.SqlClient;

namespace ShootAndKrol.Data
{
    public class UserService
    {
        private Db db = new Db();

        public bool Login(string login, string password)
        {
            db.Open();

            string query = "SELECT COUNT(*) FROM Users WHERE Login=@l AND Password=@p";

            SqlCommand cmd = new SqlCommand(query, db.Connection);

            cmd.Parameters.AddWithValue("@l", login);
            cmd.Parameters.AddWithValue("@p", password);

            int count = (int)cmd.ExecuteScalar();

            db.Close();

            return count > 0;
        }

        public bool UserExists(string login)
        {
            db.Open();

            string query = "SELECT COUNT(*) FROM Users WHERE Login=@l";

            SqlCommand cmd = new SqlCommand(query, db.Connection);
            cmd.Parameters.AddWithValue("@l", login);

            int count = (int)cmd.ExecuteScalar();

            db.Close();

            return count > 0;
        }

        public User GetUser(string login, string password)
        {
            db.Open();

            string query = "SELECT * FROM Users WHERE Login=@l AND Password=@p";

            SqlCommand cmd = new SqlCommand(query, db.Connection);

            cmd.Parameters.AddWithValue("@l", login);
            cmd.Parameters.AddWithValue("@p", password);

            SqlDataReader r = cmd.ExecuteReader();

            User user = null;

            if (r.Read())
            {
                user = new User
                {
                    Id = (int)r["Id"],
                    RoleId = (int)r["RoleId"],
                    IsFrozen = (bool)r["IsFrozen"]
                };
            }

            db.Close();

            return user;
        }

        public void Register(string login, string password, string email, string nick)
        {
            db.Open();

            string query = @"
INSERT INTO Users (Login, Password, Email, DisplayName, RoleId, IsFrozen)
VALUES (@login, @password, @email, @nick, 2, 0)";

            SqlCommand cmd = new SqlCommand(query, db.Connection);

            cmd.Parameters.AddWithValue("@login", login);
            cmd.Parameters.AddWithValue("@password", password);
            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@nick", nick);

            cmd.ExecuteNonQuery();

            db.Close();
        }
    }
}