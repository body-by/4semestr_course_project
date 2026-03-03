using lab4_5_wpf_.Controls;
using MyRecipies_DAL;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    /// Interaction logic for MyRecipesPage2.xaml
    /// </summary>
    public partial class MyRecipesPage2 : Page
    {
        public ObservableCollection<Recipe> Recipes { get; set; } = new ObservableCollection<Recipe>();
        Frame _frame;
        int cuid;
        public MyRecipesPage2(Frame frame)
        {
            InitializeComponent();
            MyNavPanel.NavigationFrame = frame;
            MySidebar.NavigationFrame = frame;
            _frame = frame;
            AppData.SaveChanges();
            cuid = AppData.repo.GetUserIdByName(UserSession.Username).Data.Value;
            foreach (var item in AppData.repo.GetAllRecipes().Data)
            {
             if(cuid == item.UserId)
                    Recipes.Add(item);
            }

            this.DataContext = Recipes;
        }

        private void RecipeCardBorder_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border border && border.Tag is int recipeId)
            {
                _frame.Navigate(new GetUserRecipePage14(_frame, recipeId));
            }
        }
    }
}
