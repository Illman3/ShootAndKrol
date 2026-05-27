using ShootAndKrol.Data;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ShootAndKrol.view
{
    public partial class ListsPage : Page
    {
        private ReadingListService service = new ReadingListService();

        private List<ReadingListItem> allBooks;

        public ListsPage()
        {
            InitializeComponent();

            LoadData();
        }

        private void LoadData()
        {
            allBooks = service.GetByUser(Session.UserId);
            BooksList.ItemsSource = allBooks;
        }

        private void StatusChanged(object sender, SelectionChangedEventArgs e)
        {
            Filter();
        }

        private void SearchChanged(object sender, TextChangedEventArgs e)
        {
            Filter();
        }

        private void SortChanged(object sender, SelectionChangedEventArgs e)
        {
            Filter();
        }

        private void FilterChanged(object sender, SelectionChangedEventArgs e)
        {
            Filter();
        }

        private void Filter()
        {
            var result = allBooks;

            if (StatusBox.SelectedItem != null)
            {
                string status = ((ComboBoxItem)StatusBox.SelectedItem).Content.ToString();
                result = result.Where(x => x.Status == status).ToList();
            }

            if (!string.IsNullOrWhiteSpace(SearchBox.Text))
            {
                result = result.Where(x =>
                    x.Title.ToLower().Contains(SearchBox.Text.ToLower()) ||
                    x.AuthorName.ToLower().Contains(SearchBox.Text.ToLower())
                ).ToList();
            }

            if (SortBox.SelectedIndex == 0)
                result = result.OrderBy(x => x.Title).ToList();
            else if (SortBox.SelectedIndex == 1)
                result = result.OrderByDescending(x => x.Title).ToList();

            BooksList.ItemsSource = result;
        }

        private void SetPlanned(object sender, RoutedEventArgs e)
        {
            ChangeStatus(sender, "Planned");
        }

        private void SetReading(object sender, RoutedEventArgs e)
        {
            ChangeStatus(sender, "Reading");
        }

        private void SetCompleted(object sender, RoutedEventArgs e)
        {
            ChangeStatus(sender, "Completed");
        }

        private void SetDropped(object sender, RoutedEventArgs e)
        {
            ChangeStatus(sender, "Dropped");
        }
        private void ChangeStatus(object sender, string status)
        {
            var button = sender as Button;
            if (button == null) return;

            var item = button.Tag as ReadingListItem;

            if (item == null) return;

            service.UpdateStatus(Session.UserId, item.BookId, status);

            LoadData();
        }
    }
}