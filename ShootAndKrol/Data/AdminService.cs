using System.Collections.Generic;
using System.Data.SqlClient;

namespace ShootAndKrol.Data
{
    public class AdminService
    {
        private Db db = new Db();

        public List<ComplaintItem> GetComplaints()
        {
            return new List<ComplaintItem>();
        }

        public List<FrozenItem> GetFrozen()
        {
            return new List<FrozenItem>();
        }

        public List<AdminUserItem> GetUsers()
        {
            List<AdminUserItem> list =
                new List<AdminUserItem>();

            db.Open();

            string query =
                "SELECT Id, Login FROM Users";

            SqlCommand cmd =
                new SqlCommand(query, db.Connection);

            SqlDataReader r =
                cmd.ExecuteReader();

            while (r.Read())
            {
                list.Add(new AdminUserItem
                {
                    Id = (int)r["Id"],
                    Login = r["Login"].ToString()
                });
            }

            db.Close();

            return list;
        }
        public void ChangeRole(int userId, string role)
        {
            int roleId = 1;

            if (role == "Author")
                roleId = 2;

            if (role == "Admin")
                roleId = 3;

            db.Open();

            string query =
                "UPDATE Users SET RoleId=@r WHERE Id=@id";

            SqlCommand cmd =
                new SqlCommand(query, db.Connection);

            cmd.Parameters.AddWithValue("@r", roleId);
            cmd.Parameters.AddWithValue("@id", userId);

            cmd.ExecuteNonQuery();

            db.Close();
        }

        public void ChangePassword(int userId, string password)
        {
            db.Open();

            string query =
                "UPDATE Users SET Password=@p WHERE Id=@id";

            SqlCommand cmd =
                new SqlCommand(query, db.Connection);

            cmd.Parameters.AddWithValue("@p", password);
            cmd.Parameters.AddWithValue("@id", userId);

            cmd.ExecuteNonQuery();

            db.Close();
        }
    }
}