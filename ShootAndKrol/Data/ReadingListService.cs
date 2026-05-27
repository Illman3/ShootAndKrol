using System.Collections.Generic;
using System.Data.SqlClient;

namespace ShootAndKrol.Data
{
    public class ReadingListService
    {
        private Db db = new Db();

        public List<ReadingListItem> GetByUser(int userId)
        {
            List<ReadingListItem> list = new List<ReadingListItem>();

            db.Open();

            string query = @"
SELECT DISTINCT
    b.Id AS BookId,
    b.Title,
    u.DisplayName AS AuthorName,
    rl.Status
FROM ReadingLists rl
JOIN Books b ON rl.BookId = b.Id
JOIN Users u ON b.AuthorId = u.Id
WHERE rl.UserId = @userId";

            SqlCommand cmd = new SqlCommand(query, db.Connection);
            cmd.Parameters.AddWithValue("@userId", userId);

            SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                list.Add(new ReadingListItem
                {
                    BookId = (int)r["BookId"],
                    Title = r["Title"].ToString(),
                    AuthorName = r["AuthorName"].ToString(),
                    Status = r["Status"].ToString()
                });
            }

            db.Close();

            return list;
        }

        public void UpdateStatus(int userId, int bookId, string status)
        {
            db.Open();

            string query = @"
UPDATE ReadingLists
SET Status = @status
WHERE UserId = @userId AND BookId = @bookId";

            SqlCommand cmd = new SqlCommand(query, db.Connection);

            cmd.Parameters.AddWithValue("@status", status);
            cmd.Parameters.AddWithValue("@userId", userId);
            cmd.Parameters.AddWithValue("@bookId", bookId);

            cmd.ExecuteNonQuery();

            db.Close();
        }

        public void Add(int userId, int bookId)
        {
            db.Open();

            string query = @"
INSERT INTO ReadingLists (UserId, BookId, Status)
VALUES (@userId, @bookId, 'Planned')";

            SqlCommand cmd = new SqlCommand(query, db.Connection);

            cmd.Parameters.AddWithValue("@userId", userId);
            cmd.Parameters.AddWithValue("@bookId", bookId);

            cmd.ExecuteNonQuery();

            db.Close();
        }
    }
}