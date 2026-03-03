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
    /// Interaction logic for AdminMainPage5.xaml
    /// </summary>
    public partial class AdminMainPage5 : Page
    {
        public Frame _frame;
        public string CurrentTable { get; set; } //текущая таблица сущностей
        public string CurrentElementType { get; set; } //текущая таблица сущностей

        ObservableCollection<Recipe> AllRecipes { get; set; }
        ObservableCollection<User> AllUsers { get; set; }
        ObservableCollection<Tag> AllTags { get; set; }
        ObservableCollection<Comment> AllComments { get; set; }
        ObservableCollection<Step> AllSteps { get; set; }

        List<string> AllRecipesTags { get; set; }

        private ObservableCollection<Recipe> currentRecipes = new ObservableCollection<Recipe>(); // для выбранного элемента
        private ObservableCollection<User> curretUser = new ObservableCollection<User>();
        private ObservableCollection<Comment> currentComment = new ObservableCollection<Comment>();
        private ObservableCollection<Tag> curretnTag = new ObservableCollection<Tag>();


        public AdminMainPage5(Frame frame)
        {
            InitializeComponent();
            _frame = frame;
            MyAdminBar.NavigationFrame = _frame;

            AllRecipes = AppData.AllRecipes;
            AllUsers = AppData.AllUsers;
            AllTags = AppData.AllTags;
            AllComments = AppData.AllComments;
            AllSteps = AppData.AllSteps;

            AllRecipesTags = GetAllTagNames(AllRecipes);

            RecipesGrid.ItemsSource = AllRecipes;
            CurrentRecipesGrid.ItemsSource = currentRecipes;
        }

        public List<string> GetAllTagNames(ObservableCollection<Recipe> recipes)
        {
            return recipes
                .SelectMany(r => r.Tags)               // объединяем все списки тегов
                .Where(t => t != null)                 // на случай, если есть null'ы
                .Select(t => t.Name)                   // берём название
                .Where(name => !string.IsNullOrEmpty(name)) // исключаем пустые
                .Distinct()                            // убираем дубликаты
                .ToList();
        }

        private void TableSelector_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (TableSelector.SelectedItem is ComboBoxItem selectedItem)
            {
                string selectedTable = selectedItem.Content.ToString();

                switch (selectedTable)
                {
                    case "Recipes":
                        RecipesGrid.ItemsSource = AllRecipes; CurrentTable = "Recipes";
                        break;
                    case "Users":
                        RecipesGrid.ItemsSource = AllUsers; CurrentTable = "Users";
                        break;
                    case "Comment":
                        AllComments = AppData.AllComments;
                        RecipesGrid.ItemsSource = AllComments; CurrentTable = "Comment";
                        break;
                    case "Tags":
                        RecipesGrid.ItemsSource = AllTags; CurrentTable = "Tags";
                        break;
                    case "Steps":
                        RecipesGrid.ItemsSource = AllSteps; CurrentTable = "Steps";
                        break;
                    default:
                        RecipesGrid.ItemsSource = AllRecipes; CurrentTable = "Recipes";
                        break;
                }
            }
        }

        private void RecipeDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (RecipesGrid.SelectedItem is Recipe selectedRecipe)
            {
                currentRecipes.Clear();
                currentRecipes.Add(selectedRecipe);
                CurrentRecipesGrid.ItemsSource = currentRecipes;
                CurrentElementType = "Recipe";
            }
            else if (RecipesGrid.SelectedItem is User selectedUser)
            {
                curretUser.Clear();
                curretUser.Add(selectedUser);
                CurrentRecipesGrid.ItemsSource = curretUser;
                CurrentElementType = "User";
            }
            else if (RecipesGrid.SelectedItem is Comment selectedComment)
            {
                currentComment.Clear();
                currentComment.Add(selectedComment);
                CurrentRecipesGrid.ItemsSource = currentComment;
                CurrentElementType = "Comment";
            }
            else if (RecipesGrid.SelectedItem is Tag selectedTag)
            {
                curretnTag.Clear();
                curretnTag.Add(selectedTag);
                CurrentRecipesGrid.ItemsSource = curretnTag;
                CurrentElementType = "Tag";

            }
        }

        private void DeleteCurrentRecipe(object sender, EventArgs e)
        {
            switch (CurrentElementType)
            {
                case "Recipe":
                    if (currentRecipes == null || currentRecipes.Count == 0)
                    { MessageBox.Show("Not found recipe for delete.", "Information", MessageBoxButton.OK, MessageBoxImage.Information); return; }
                    else
                    {
                        Recipe curRec = currentRecipes[0];

                        var res = AppData.repo.DelRecipe(curRec.Id);
                        if (!res.IsSuccess)
                        { MessageBox.Show(res.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error); return; }
                        else
                        {
                            AppData.SaveChanges();
                            AllRecipes.Remove(curRec);
                            currentRecipes.RemoveAt(0);
                        }

                    }
                    break;

                case "User":
                    if (curretUser == null || curretUser.Count == 0)
                    { MessageBox.Show("There is no user to delete.", "Information", MessageBoxButton.OK, MessageBoxImage.Information); return; }
                    else
                    {
                        var curRec = curretUser[0];

                        if (curRec.Status == "Admin") { MessageBox.Show("You can`t delete admin!", "Error", MessageBoxButton.OK, MessageBoxImage.Error); return; }

                        var res = AppData.repo.DelUser(curRec.Id);
                        if (!res.IsSuccess)
                        { MessageBox.Show(res.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error); return; }
                        else
                        {
                            AppData.SaveChanges();
                            AllUsers.Remove(curRec);
                            curretUser.RemoveAt(0);
                        }

                    }
                    break;

                case "Comment":
                    if (currentComment == null || currentComment.Count == 0)
                    { MessageBox.Show("There is no comment to delete.", "Information", MessageBoxButton.OK, MessageBoxImage.Information); return; }
                    else
                    {
                        var curRec = currentComment[0];

                        var res = AppData.repo.DelComment(curRec.Id);
                        if (!res.IsSuccess)
                        { MessageBox.Show(res.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error); return; }
                        else
                        {
                            AppData.SaveChanges();
                            AllComments.Remove(curRec);
                            currentComment.RemoveAt(0);
                        }

                    }
                    break;

                case "Tag":
                    if (curretnTag == null || curretnTag.Count == 0)
                    { MessageBox.Show("There is no tag to delete.", "Information", MessageBoxButton.OK, MessageBoxImage.Information); return; }
                    else
                    {
                        var curRec = curretnTag[0];

                        var res = AppData.repo.DelTag(curRec.Id);
                        if (!res.IsSuccess)
                        { MessageBox.Show(res.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error); return; }
                        else
                        {
                            AppData.SaveChanges();
                            AllTags.Remove(curRec);
                            curretnTag.RemoveAt(0);
                        }

                    }
                    break;
            }
        }

        private void UpdateCurrentRecipe(object sender, EventArgs e)
        {
            if (currentRecipes == null || currentRecipes.Count == 0)
            { MessageBox.Show("There is no user to update.", "Information", MessageBoxButton.OK, MessageBoxImage.Information); return; }
            else
            {
                Recipe curRec = currentRecipes[0];
                _frame.Navigate(new UpdRecipePage7(_frame, curRec.Id));
            }
        }
    }
}
