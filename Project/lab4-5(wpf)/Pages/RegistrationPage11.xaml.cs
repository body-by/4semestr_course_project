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
using MyRecipies_DAL;

namespace lab4_5_wpf_.Pages
{
    /// <summary>
    /// Interaction logic for RegistrationPage11.xaml
    /// </summary>
    public partial class RegistrationPage11 : Page
    {
        private Frame _frame;
        public RegistrationPage11(Frame frame)
        {
            InitializeComponent();
            _frame = frame;
        }

        void GoToBack(object sender, RoutedEventArgs e) { _frame.GoBack(); }

        void RegistrationButton_Click(object sender, RoutedEventArgs e) 
        {
            string l = LoginBox.Text;
            string p = PasswordBox.Password;
            string cp = ConfirmBox.Password;

            if (string.IsNullOrEmpty(l)) { MessageBox.Show("Enter your username.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            if (l.Length > 100) { MessageBox.Show("The login must not exceed 100 characters.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            if(AppData.repo.GetUserIdByName(l).IsSuccess) { MessageBox.Show("The user with this username is already in the database.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            if (string.IsNullOrEmpty(p)) { MessageBox.Show("Enter the password.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            if (p.Length > 100) { MessageBox.Show("The password must not exceed 100 characters.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            if(p != cp) { MessageBox.Show("The passwords don't match.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            if(!AppData.repo.AddUser(new User { Name = l, Password = p, Status = "User" }).IsSuccess)
            { MessageBox.Show("Couldn't add user.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            AppData.SaveChanges();
            _frame.Navigate(new LoginPage3(_frame));
        }

    }
}
