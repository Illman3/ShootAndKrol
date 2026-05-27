using ShootAndKrol.Data;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace ShootAndKrol.view
{
    public partial class BookPage : Page
    {
        private Db db = new Db();

        private int bookId;
        private int authorId;

        public BookPage(int id)
        {
            InitializeComponent();

            bookId = id;

            LoadBook();
            LoadReviews();

            if (Session.RoleId == 3)
                FreezeBookBtn.Visibility = Visibility.Visible;
        }

        private void LoadBook()
        {
            db.Open();

            string query = @"
SELECT 
    b.Title,
    b.Description,
    b.Content,
    b.AuthorId,
    u.DisplayName,
    g.Name AS GenreName
FROM Books b
JOIN Users u ON b.AuthorId = u.Id
JOIN BookGenres bg ON b.Id = bg.BookId
JOIN Genres g ON bg.GenreId = g.Id
WHERE b.Id=@id";

            SqlCommand cmd = new SqlCommand(query, db.Connection);
            cmd.Parameters.AddWithValue("@id", bookId);

            SqlDataReader r = cmd.ExecuteReader();

            if (r.Read())
            {
                TitleText.Text = r["Title"].ToString();

                DescriptionText.Text = r["Description"].ToString();

                ContentText.Text = r["Content"].ToString();

                AuthorText.Text = "Автор: " + r["DisplayName"].ToString();

                GenresText.Text = "Жанр: " + r["GenreName"].ToString();

                authorId = (int)r["AuthorId"];
            }

            db.Close();
        }

        private void LoadReviews()
        {
            List<Review> list = new List<Review>();

            db.Open();

            string query = @"
SELECT 
    r.Id,
    r.Text,
    r.Rating,
    u.DisplayName
FROM Reviews r
JOIN Users u ON r.UserId = u.Id
WHERE r.BookId=@id";

            SqlCommand cmd = new SqlCommand(query, db.Connection);

            cmd.Parameters.AddWithValue("@id", bookId);

            SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                list.Add(new Review
                {
                    Id = (int)r["Id"],

                    Text = r["Text"].ToString(),

                    Rating = (int)r["Rating"],

                    UserName = r["DisplayName"].ToString(),

                    FreezeVisibility = Session.RoleId == 3
                        ? "Visible"
                        : "Collapsed"
                });
            }

            ReviewsList.ItemsSource = list;

            db.Close();
        }

        private void AddReview_Click(object sender, RoutedEventArgs e)
        {
            if (RatingBox.SelectedItem == null)
                return;

            int rating =
                int.Parse(
                    ((ComboBoxItem)RatingBox.SelectedItem)
                    .Content
                    .ToString()
                );

            db.Open();

            string query = @"
INSERT INTO Reviews(UserId, BookId, Rating, Text)
VALUES(@userId, @bookId, @rating, @text)";

            SqlCommand cmd = new SqlCommand(query, db.Connection);

            cmd.Parameters.AddWithValue("@userId", Session.UserId);

            cmd.Parameters.AddWithValue("@bookId", bookId);

            cmd.Parameters.AddWithValue("@rating", rating);

            cmd.Parameters.AddWithValue("@text", ReviewBox.Text);

            cmd.ExecuteNonQuery();

            db.Close();

            LoadReviews();

            ReviewBox.Clear();
        }

        private void ComplaintBookBtn_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Жалоба на книгу отправлена");
        }

        private void ComplaintAuthorBtn_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Жалоба на автора отправлена");
        }

        private void ComplaintReview_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Жалоба на отзыв отправлена");
        }

        private void FreezeBookBtn_Click(object sender, RoutedEventArgs e)
        {
            db.Open();

            string query =
                "UPDATE Books SET IsFrozen=1 WHERE Id=@id";

            SqlCommand cmd =
                new SqlCommand(query, db.Connection);

            cmd.Parameters.AddWithValue("@id", bookId);

            cmd.ExecuteNonQuery();

            db.Close();

            MessageBox.Show("Книга заморожена");
        }

        private void FreezeReview_Click(object sender, RoutedEventArgs e)
        {
            var review =
                ((Button)sender).DataContext as Review;

            db.Open();

            string query =
                "UPDATE Reviews SET IsFrozen=1 WHERE Id=@id";

            SqlCommand cmd =
                new SqlCommand(query, db.Connection);

            cmd.Parameters.AddWithValue("@id", review.Id);

            cmd.ExecuteNonQuery();

            db.Close();

            MessageBox.Show("Отзыв заморожен");
        }
    }
}