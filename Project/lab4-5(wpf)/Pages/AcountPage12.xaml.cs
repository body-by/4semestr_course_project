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
    /// Interaction logic for AcountPage12.xaml
    /// </summary>
    public partial class AcountPage12 : Page
    {
        Frame _frame;
        public AcountPage12(Frame frame)
        {
            InitializeComponent();
            this._frame = frame;
            LoginBlock.Text = UserSession.Username;
            StatusBlock.Text = UserSession.Role;
            BLBox.Text = UserSession.BlackList;
        }

        void GoToBack(object sender, RoutedEventArgs e) { _frame.GoBack(); }
        void LogOut(object sender, RoutedEventArgs e) { _frame.Navigate(new LoginPage3(_frame)); }
        void SaveBlackList(object sender, RoutedEventArgs e)
        {
            string blacklisttags = BLBox.Text;
            if (blacklisttags.Length > 999) { MessageBox.Show("Too many symbols in black list!", "Error", MessageBoxButton.OK, MessageBoxImage.Error); }

            var u = AppData.repo.GetUserById(AppData.repo.GetUserIdByName(UserSession.Username).Data.Value);
            u.Data.BlackLitTags = blacklisttags;
            AppData.repo.UpdUser(AppData.repo.GetUserIdByName(UserSession.Username).Data.Value, u.Data);

            AppData.SaveChanges();
            UserSession.BlackList = blacklisttags;

            if (UserSession.Role == "Admin")
                _frame.Navigate(new AdminMainPage5(_frame));
            else
                _frame.Navigate(new RecomendationPage1(_frame));
        }
    }

    
}
