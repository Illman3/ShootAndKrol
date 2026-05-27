using System.Collections.Generic;
using System.Data.SqlClient;

namespace ShootAndKrol.Data
{
    public class AuthorService
    {
        private Db db = new Db();

        public List<AuthorBookItem> GetBooks(int userId)
        {
            List<AuthorBookItem> list =
                new List<AuthorBookItem>();

            db.Open();

            string query = @"
SELECT
    b.Id,
    b.Title,
    g.Name AS GenreName,
    b.IsFrozen
FROM Books b
JOIN BookGenres bg ON b.Id = bg.BookId
JOIN Genres g ON bg.GenreId = g.Id
WHERE b.AuthorId = @id";

            SqlCommand cmd =
                new SqlCommand(query, db.Connection);

            cmd.Parameters.AddWithValue("@id", userId);

            SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                list.Add(new AuthorBookItem
                {
                    Id = (int)r["Id"],
                    Title = r["Title"].ToString(),
                    GenreName = r["GenreName"].ToString(),
                    IsFrozen = (bool)r["IsFrozen"]
                });
            }

            db.Close();

            return list;
        }
    }
}