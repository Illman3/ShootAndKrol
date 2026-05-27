using ShootAndKrol.Data;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace ShootAndKrol.view
{
    public partial class AuthorPage : Page
    {
        private AuthorService service = new AuthorService();

        public AuthorPage()
        {
            InitializeComponent();
            LoadBooks();
        }

        private void LoadBooks()
        {
            BooksList.ItemsSource =
                service.GetBooks(Session.UserId);
        }

        private void AddBook_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.Instance.Navigate(new AddBookPage());
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            var book = ((Button)sender).Tag as AuthorBookItem;

            MainWindow.Instance.Navigate(
                new EditBookPage(book.Id)
            );
        }

        private void Appeal_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Жалоба отправлена");
        }
    }
}