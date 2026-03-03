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
    /// Interaction logic for NavPanel.xaml
    /// </summary>
    public partial class NavPanel : UserControl
    {
        public Frame NavigationFrame { get; set; }

        public NavPanel()
        {
            InitializeComponent();
        }

        public void GoToRecomendationPage1_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationFrame != null)
                NavigationFrame.Navigate(new RecomendationPage1(NavigationFrame));
        }

        public void GoToMyRecipesPage2_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationFrame != null)
                NavigationFrame.Navigate(new MyRecipesPage2(NavigationFrame));
        }
    }
}
