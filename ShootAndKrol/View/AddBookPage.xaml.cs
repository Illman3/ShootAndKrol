using ShootAndKrol.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace ShootAndKrol.view
{
    public partial class AddBookPage : Page
    {
        private Db db = new Db();
        public AddBookPage()
        {
            InitializeComponent();
            GenreBox.Items.Add("Фэнтези");
            GenreBox.Items.Add("Роман");
            GenreBox.Items.Add("Хоррор");
        }
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            db.Open();
            string query = @"
INSERT INTO Books
(Title, Description, Content, AuthorId, IsFrozen)
VALUES
(@t, @d, @c, @a, 0);
SELECT SCOPE_IDENTITY();";
            SqlCommand cmd =
                new SqlCommand(query, db.Connection);
            cmd.Parameters.AddWithValue("@t", TitleBox.Text);
            cmd.Parameters.AddWithValue("@d", DescriptionBox.Text);
            cmd.Parameters.AddWithValue("@c", ContentBox.Text);
            cmd.Parameters.AddWithValue("@a", Session.UserId);
            int bookId =
                System.Convert.ToInt32(
                    cmd.ExecuteScalar()
                );
            string genreQuery = @"
INSERT INTO BookGenres(BookId, GenreId)
VALUES(@b, 1)";
            SqlCommand genreCmd =
                new SqlCommand(genreQuery, db.Connection);
            genreCmd.Parameters.AddWithValue("@b", bookId);
            genreCmd.ExecuteNonQuery();
            db.Close();
            MessageBox.Show("Книга добавлена");
        }
    }
}