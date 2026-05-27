using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ShootAndKrol.Data;

namespace ShootAndKrol.view
{
    public partial class CatalogPage : Page
    {
        private BookService bookService = new BookService();
        private ReadingListService readingListService = new ReadingListService();

        private List<Book> allBooks;

        public CatalogPage()
        {
            InitializeComponent();

            allBooks = bookService.GetBooks();
            BooksList.ItemsSource = allBooks;

            GenreBox.ItemsSource = bookService.GetGenres();
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void SortBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void GenreBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            var result = allBooks;

            if (!string.IsNullOrWhiteSpace(SearchBox.Text))
            {
                result = result.Where(x =>
                    x.Title.ToLower().Contains(SearchBox.Text.ToLower()) ||
                    x.AuthorName.ToLower().Contains(SearchBox.Text.ToLower())
                ).ToList();
            }

            if (GenreBox.SelectedItem != null)
            {
                string genre = GenreBox.SelectedItem.ToString();
                result = result.Where(x => x.GenreName == genre).ToList();
            }

            if (SortBox.SelectedIndex == 0)
                result = result.OrderBy(x => x.Title).ToList();
            else if (SortBox.SelectedIndex == 1)
                result = result.OrderByDescending(x => x.Title).ToList();

            BooksList.ItemsSource = result;
        }

        private void BooksList_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            var book = BooksList.SelectedItem as Book;

            if (book != null)
            {
                MainWindow.Instance.Navigate(new BookPage(book.Id));
            }
        }

        private void AddToList_Click(object sender, RoutedEventArgs e)
        {
            var book = (sender as Button)?.DataContext as Book;

            if (book != null)
            {
                readingListService.Add(Session.UserId, book.Id);

                MessageBox.Show("Добавлено в список");
            }
        }
    }
}