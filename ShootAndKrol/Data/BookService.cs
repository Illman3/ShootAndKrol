using System.Collections.Generic;
using System.Data.SqlClient;

namespace ShootAndKrol.Data
{
    public class BookService
    {
        private Db db = new Db();

        public List<Book> GetBooks()
        {
            List<Book> list = new List<Book>();

            db.Open();

            string query = @"
                SELECT 
                    b.Id,
                    b.Title,
                    b.Description,
                    u.DisplayName AS AuthorName,
                    g.Name AS GenreName
                FROM Books b
                INNER JOIN Users u ON b.AuthorId = u.Id
                INNER JOIN BookGenres bg ON b.Id = bg.BookId
                INNER JOIN Genres g ON bg.GenreId = g.Id";

            SqlCommand cmd = new SqlCommand(query, db.Connection);
            SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                list.Add(new Book
                {
                    Id = (int)r["Id"],
                    Title = r["Title"].ToString(),
                    Description = r["Description"].ToString(),
                    AuthorName = r["AuthorName"].ToString(),
                    GenreName = r["GenreName"].ToString()
                });
            }

            db.Close();

            return list;
        }

        public List<string> GetGenres()
        {
            List<string> list = new List<string>();

            db.Open();

            string query = "SELECT Name FROM Genres";

            SqlCommand cmd = new SqlCommand(query, db.Connection);
            SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                list.Add(r["Name"].ToString());
            }

            db.Close();

            return list;
        }
    }
}