using ShootAndKrol.Data;
using System.Windows;
using System.Windows.Controls;

namespace ShootAndKrol.view
{
    public partial class AdminPage : Page
    {
        private AdminService service = new AdminService();
        public AdminPage()
        {
            InitializeComponent();
            ComplaintsList.ItemsSource =
                service.GetComplaints();
            FrozenList.ItemsSource =
                service.GetFrozen();
            UsersList.ItemsSource =
                service.GetUsers();
        }
        private void AcceptComplaint_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Жалоба принята");
        }
        private void RejectComplaint_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Жалоба отклонена");
        }
        private void RoleChanged(object sender, SelectionChangedEventArgs e)
        {
            if (((ComboBox)sender).SelectedItem == null)
                return;
            var user =
                ((ComboBox)sender).Tag as AdminUserItem;
            string role =
                ((ComboBoxItem)((ComboBox)sender)
                .SelectedItem)
                .Content
                .ToString();
            service.ChangeRole(user.Id, role);
        }
        private void ChangePassword_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var user =
                button.Tag as AdminUserItem;
            var stack =
                button.Parent as StackPanel;
            var pass =
                stack.Children[2] as PasswordBox;
            service.ChangePassword(
                user.Id,
                pass.Password
            );
            MessageBox.Show("Пароль изменён");
        }
    }
}