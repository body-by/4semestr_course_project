using lab4_5_wpf_.Pages;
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

namespace lab4_5_wpf_.Controls
{
    /// <summary>
    /// Interaction logic for AdminSideBar.xaml
    /// </summary>
    public partial class AdminSideBar : UserControl
    {
        public Frame NavigationFrame { get; set; }

        public AdminSideBar()
        {
            InitializeComponent();
        }

        public void GotoAddNewRecipe(object sender, RoutedEventArgs e)
        {
            NavigationFrame.Navigate(new AddNewRecipePage6(NavigationFrame));
        }
        
        public void GotoSearch(object sender, RoutedEventArgs e)
        {
            NavigationFrame.Navigate(new SearchPage8(NavigationFrame));
        }

        private void Exit_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            using (System.IO.StreamWriter writer = new System.IO.StreamWriter("log.txt", true))
            {
                writer.WriteLine("Exiting the app: " + DateTime.Now.ToShortDateString() + " " +
                DateTime.Now.ToLongTimeString());
                writer.Flush();
            }

            Application.Current.Shutdown();
        }

        void GoToAccountPage(object sender, RoutedEventArgs e) { NavigationFrame.Navigate(new AcountPage12(NavigationFrame)); }
    }
}
