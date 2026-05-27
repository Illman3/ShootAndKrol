using ShootAndKrol.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace ShootAndKrol.view
{
    public partial class EditBookPage : Page
    {
        private Db db = new Db();
        private int bookId;
        public EditBookPage(int id)
        {
            InitializeComponent();
            bookId = id;
            LoadBook();
        }
        private void LoadBook()
        {
            db.Open();
            string query = @"
SELECT Title, Description, Content
FROM Books
WHERE Id = @id";
            SqlCommand cmd =
                new SqlCommand(query, db.Connection);
            cmd.Parameters.AddWithValue("@id", bookId);
            SqlDataReader r = cmd.ExecuteReader();
            if (r.Read())
            {
                TitleBox.Text = r["Title"].ToString();
                DescriptionBox.Text = r["Description"].ToString();
                ContentBox.Text = r["Content"].ToString();
            }
            db.Close();
        }
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            db.Open();
            string query = @"
UPDATE Books
SET
    Title = @t,
    Description = @d,
    Content = @c
WHERE Id = @id";
            SqlCommand cmd =
                new SqlCommand(query, db.Connection);
            cmd.Parameters.AddWithValue("@t", TitleBox.Text);
            cmd.Parameters.AddWithValue("@d", DescriptionBox.Text);
            cmd.Parameters.AddWithValue("@c", ContentBox.Text);
            cmd.Parameters.AddWithValue("@id", bookId);
            cmd.ExecuteNonQuery();
            db.Close();
            MessageBox.Show("Книга обновлена");
        }
    }
}