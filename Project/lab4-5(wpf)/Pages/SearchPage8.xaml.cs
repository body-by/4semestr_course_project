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
using MyRecipies_DAL;

namespace lab4_5_wpf_.Pages
{
    /// <summary>
    /// Interaction logic for SearchPage8.xaml
    /// </summary>
    public partial class SearchPage8 : Page
    {
        private Frame _frame;
        private ObservableCollection<Recipe> res = new ObservableCollection<Recipe>();

        public SearchPage8(Frame frame)
        {
            InitializeComponent();
            _frame = frame;
            res = AppData.AllRecipes;
        }

        void GoToBack(object sender, RoutedEventArgs e) { _frame.GoBack(); }

        void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            string requestName = SearchTextBox.Text;
            if (string.IsNullOrEmpty(requestName)) { MessageBox.Show("Enter the name of the recipe.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            if (requestName.Length > 100) { MessageBox.Show("The name of the recipe must not exceed 100 characters.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            string requestType = requestName.StartsWith("#") ? "tag" : "recipeName";

            switch (requestType)
            { 
                case "tag":
                    string tag = requestName.Substring(1);
                    var tagResults = new ObservableCollection<Recipe>(
                        res.Where(r => r.Tags != null && r.Tags.Any(t => t.Name.Equals(tag, StringComparison.OrdinalIgnoreCase)))
                    );
                    SearchResultsList.ItemsSource = tagResults;
                    break;

                case "recipeName":
                    string keyword = requestName.ToLower();

                    var nameResults = new ObservableCollection<Recipe>(
                    res.Where(r =>
                        (!string.IsNullOrEmpty(r.Name) && r.Name.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0) ||

                        (!string.IsNullOrWhiteSpace(r.IngredientsStr) &&
                            r.IngredientsStr
                                .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                                .Select(part => part.Split('-').FirstOrDefault())
                                .Any(ingredient => ingredient != null && ingredient.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                        )
                    )
                );
                    SearchResultsList.ItemsSource = nameResults;
                    break;
            }
        }

        private void RecipeCardBorder_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border border && border.Tag is int recipeId)
            {
                _frame.Navigate(new GetRecipePage9(_frame, recipeId));
            }
        }
    }
}
