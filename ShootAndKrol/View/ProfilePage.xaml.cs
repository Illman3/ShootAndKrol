using ShootAndKrol.Data;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace ShootAndKrol.view
{
    public partial class ProfilePage : Page
    {
        private Db db = new Db();

        public ProfilePage()
        {
            InitializeComponent();
            LoadUser();
            LoadReviews();
        }

        private void LoadUser()
        {
            db.Open();

            string query = @"
SELECT Login, Email, DisplayName, RoleId, IsFrozen
FROM Users
WHERE Id = @id";

            SqlCommand cmd = new SqlCommand(query, db.Connection);
            cmd.Parameters.AddWithValue("@id", Session.UserId);

            SqlDataReader r = cmd.ExecuteReader();

            if (r.Read())
            {
                NameText.Text = r["DisplayName"].ToString();
                LoginText.Text = "Логин: " + r["Login"];
                EmailText.Text = "Email: " + r["Email"];

                int role = (int)r["RoleId"];

                RoleText.Text =
                    role == 1 ? "Админ" :
                    role == 2 ? "Автор" :
                    "Пользователь";

                bool frozen = (bool)r["IsFrozen"];

                if (frozen)
                {
                    FreezeWarning.Text = "Аккаунт заморожен";
                    FreezeWarning.Visibility = Visibility.Visible;
                    AppealBtn.Visibility = Visibility.Visible;
                }
            }

            db.Close();
        }

        private void LoadReviews()
        {
            List<UserReviewItem> list = new List<UserReviewItem>();

            db.Open();

            string query = @"
SELECT r.Text, r.Rating, b.Title AS BookTitle
FROM Reviews r
JOIN Books b ON r.BookId = b.Id
WHERE r.UserId = @id";

            SqlCommand cmd = new SqlCommand(query, db.Connection);
            cmd.Parameters.AddWithValue("@id", Session.UserId);

            SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                list.Add(new UserReviewItem
                {
                    BookTitle = r["BookTitle"].ToString(),
                    Text = r["Text"].ToString(),
                    Rating = (int)r["Rating"]
                });
            }

            db.Close();

            ReviewsList.ItemsSource = list;
        }

        private void RequestAuthor_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Заявки авторов отключены");
        }

        private void Appeal_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Жалоба отправлена");
        }
    }
}