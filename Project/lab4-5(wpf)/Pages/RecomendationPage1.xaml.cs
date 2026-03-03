using lab4_5_wpf_.Controls;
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
using System.Text.RegularExpressions;

namespace lab4_5_wpf_.Pages
{
    /// <summary>
    /// Interaction logic for RecomendationPage1.xaml
    /// </summary>
    public partial class RecomendationPage1 : Page
    {
        public ObservableCollection<Recipe> Recipes { get; set; } = new ObservableCollection<Recipe>();
        Frame _frame;
        public RecomendationPage1(Frame frame)
        {
            InitializeComponent();
            _frame = frame;
            MyNavPanel.NavigationFrame = frame;
            MySidebar.NavigationFrame = frame;
            AppData.SaveChanges();

            var blackListTags = SplitStringIntoWords(UserSession.BlackList);
            var allRecipes = AppData.repo.GetAllRecipes().Data;

            var allowedRecipes = allRecipes
                .Where(recipe => RecipeIsAllowed(recipe, blackListTags))
                .ToList();



            Recipes = new ObservableCollection<Recipe>(allowedRecipes);


            this.DataContext = Recipes;
        }

        private void RecipeCardBorder_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border border && border.Tag is int recipeId)
            {
                _frame.Navigate(new GetRecipePage9(_frame, recipeId));
            }
        }


        public List<string> SplitStringIntoWords(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return new List<string>();
            return input
                .ToLower()
                .Split(new[] { ' ', '\n', '\r', ',', '.', ';' }, StringSplitOptions.RemoveEmptyEntries)
                .ToList();
        }

        private bool RecipeIsAllowed(Recipe recipe, List<string> blackList)
        {
            foreach (var tag in recipe.Tags)
            {
                var tagWords = tag.Name.Trim().ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (tagWords.Any(w => blackList.Contains(w)))
                    return false;
            }

            if (!string.IsNullOrWhiteSpace(recipe.IngredientsStr))
            {
                string pattern = @"\(([^()-]+?)\s*-\s*.+?\)";
                var matches = Regex.Matches(recipe.IngredientsStr, pattern);

                foreach (Match match in matches)
                {
                    var ingredientName = match.Groups[1].Value.Trim().ToLower();

                    var ingredientWords = ingredientName
                        .Split(new[] { ' ', ',', '.', '(', ')', '«', '»', '–', '-' }, StringSplitOptions.RemoveEmptyEntries);

                    if (ingredientWords.Any(w => blackList.Contains(w)))
                        return false;
                }
            }

            return true;
        }

    }
}
