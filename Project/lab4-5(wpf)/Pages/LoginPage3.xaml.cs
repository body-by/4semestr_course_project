using MyRecipies_DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace lab4_5_wpf_.Pages
{
    /// <summary>
    /// Interaction logic for LoginPage3.xaml
    /// </summary>
    public partial class LoginPage3 : Page
    {
        private Frame _frame;
        public LoginPage3(Frame frame)
        {
            InitializeComponent();
            _frame = frame;
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginBox.Text.Trim();
            string password = PasswordBox.Password;
            bool found = false;

            List<User> users = AppData.repo.GetAllUsers().Data.Where(u => u.Status == "User").ToList();
            List<User> admins = AppData.repo.GetAllUsers().Data.Where(u => u.Status == "Admin").ToList();

            //admins
            foreach (var a in admins)
            {
                if(login == a.Name && password == a.Password)
                {
                    UserSession.Username = login;
                    UserSession.Role = a.Status;
                    UserSession.BlackList = a.BlackLitTags;
                    found = true;
                    NavigationService.Navigate(new AdminMainPage5(_frame));
                }
            }
            //users
            foreach (var u in users)
            {
                if (login == u.Name && password == u.Password)
                {
                    UserSession.Username = login;
                    UserSession.Role = u.Status;
                    UserSession.BlackList = u.BlackLitTags;
                    found = true;
                    NavigationService.Navigate(new MyRecipesPage2(_frame));
                }
            }
            if(!found)
                MessageBox.Show("Invalid login or password!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        void GoToRegistration(object sender, RoutedEventArgs e) { _frame.Navigate(new RegistrationPage11(_frame)); }
    }
}
