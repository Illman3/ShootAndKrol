using ShootAndKrol.Data;
using ShootAndKrol.view;
using System.Windows;
using System.Windows.Controls;

namespace ShootAndKrol.view
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            Instance = this;

            ApplyPermissions();

            MainFrame.Content = new CatalogPage();
        }

        // глобальный доступ к окну (для навигации)
        public static MainWindow Instance { get; private set; }

        // главный Frame
        public Frame MainFrame => MainFrameControl;

        private void ApplyPermissions()
        {
            if (Session.RoleId != 3)
                BtnAdmin.Visibility = Visibility.Collapsed;

            if (Session.RoleId != 2)
                BtnAuthor.Visibility = Visibility.Collapsed;

            if (!Session.IsFrozen)
                BtnFreeze.Visibility = Visibility.Collapsed;
        }

        // навигация между страницами
        public void Navigate(Page page)
        {
            MainFrameControl.Content = page;
        }

        // кнопки меню
        private void BtnCatalog_Click(object sender, RoutedEventArgs e)
        {
            Navigate(new CatalogPage());
        }

        private void BtnLists_Click(object sender, RoutedEventArgs e)
        {
            Navigate(new ListsPage());
        }

        private void BtnAdmin_Click(object sender, RoutedEventArgs e)
        {
            Navigate(new AdminPage());
        }

        private void BtnAuthor_Click(object sender, RoutedEventArgs e)
        {
            Navigate(new AuthorPage());
        }

        private void BtnFreeze_Click(object sender, RoutedEventArgs e)
        {
            Navigate(new FreezePage());
        }

        private void BtnProfile_Click(object sender, RoutedEventArgs e)
        {
            Navigate(new ProfilePage());
        }
    }
}