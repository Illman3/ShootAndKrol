using ShootAndKrol.Data;
using System.Windows;

namespace ShootAndKrol.view
{
    public partial class AuthWindow : Window
    {
        UserService service = new UserService();

        public AuthWindow()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            bool ok = service.Login(LoginBox.Text, PasswordBox.Password);

            if (!ok)
            {
                MessageBox.Show("Неверный логин или пароль");
                return;
            }

            var user = service.GetUser(LoginBox.Text, PasswordBox.Password);

            Session.UserId = user.Id;
            Session.RoleId = user.RoleId;
            Session.IsFrozen = user.IsFrozen;

            MainWindow w = new MainWindow();
            w.Show();
            this.Close();
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LoginBox.Text) ||
                string.IsNullOrWhiteSpace(PasswordBox.Password) ||
                string.IsNullOrWhiteSpace(EmailBox.Text) ||
                string.IsNullOrWhiteSpace(NickBox.Text))
            {
                MessageBox.Show("Заполните все поля");
                return;
            }

            bool exists = service.UserExists(LoginBox.Text);

            if (exists)
            {
                MessageBox.Show("Логин уже существует");
                return;
            }

            service.Register(
                LoginBox.Text,
                PasswordBox.Password,
                EmailBox.Text,
                NickBox.Text
            );

            MessageBox.Show("Регистрация успешна");
        }
    }
}