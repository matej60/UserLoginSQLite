using System.Windows;
using UserLoginSQLite.Controllers;
using UserLoginSQLite.Models;
using UserLoginSQLite.Views;

namespace UserLoginSQLite.Views
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private DataHandler handler = new DataHandler();

        public MainWindow()
        {
            InitializeComponent();

        }
        private void Login(object sender, RoutedEventArgs e)
        {
            string username = Name.Text;
            string password = Password.Password;

            password = Controllers.PasswordHelper.Hash(password);

            User user = handler.Login(username, password);

            if (user == null)
            {
                MessageBox.Show("špatné jméno nebo heslo");
                return;
            }

            UserList userList = new UserList(user, handler);
            userList.Show();
            this.Close();

        }
    }
}