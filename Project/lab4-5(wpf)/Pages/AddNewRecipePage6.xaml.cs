using MyRecipies_DAL;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
    /// Interaction logic for AddNewRecipePage6.xaml
    /// </summary>
    public partial class AddNewRecipePage6 : Page
    {
        private Frame _frame;
        private ObservableCollection<StepItem> _steps = new ObservableCollection<StepItem>();//Шаги, которые добавятся в бд

        public AddNewRecipePage6(Frame frame)
        {
            InitializeComponent();
            _frame = frame;
            StepsList.ItemsSource = _steps;
        }

        public void GoToBack(object sender, RoutedEventArgs e)
        {
            _frame.GoBack();
        }

        private void ImageBorder_Click(object sender, MouseButtonEventArgs e)
        {
            var openFileDialog = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "Image files (*.jpg, *.jpeg, *.png)|*.jpg;*.jpeg;*.png"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                SetImage(openFileDialog.FileName);
            }
        }

        private void SetImage(string filePath)
        {
            try
            {
                BitmapImage bitmap = new BitmapImage(new Uri(filePath));
                PreviewImage.Source = bitmap;
                PreviewImage.Visibility = Visibility.Visible;
                DropText.Visibility = Visibility.Collapsed;

                // Если хочешь сохранить путь/байты — можешь это сделать здесь
            }
            catch
            {
                MessageBox.Show("Invalid image file.");
            }
        }

        public void TryAddNewRecipe(object sender, RoutedEventArgs e)
        {
            if (PreviewImage.Source is not BitmapImage bitmapImage || bitmapImage.UriSource == null) { MessageBox.Show("Please add an image of the recipe.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            string recipeImage = bitmapImage.UriSource.LocalPath;
            string recipeName = RName.Text.Trim();
            string recipeDescription = RDescription.Text.Trim();
            string recipeTags = RTags.Text.Trim();

            if (string.IsNullOrEmpty(recipeName)) { MessageBox.Show("Enter the name of the recipe.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            if (recipeName.Length > 100) { MessageBox.Show("The name of the recipe must not exceed 100 characters.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            if(recipeName.StartsWith("#")) { MessageBox.Show("The name of the recipe should not contain # .", "Error", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            if (string.IsNullOrEmpty(recipeDescription)) { MessageBox.Show("Enter the recipe description.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            if (recipeDescription.Length > 2000) { MessageBox.Show("The description should not exceed 2000 characters.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            if (string.IsNullOrEmpty(recipeTags)) { MessageBox.Show("Enter at least one tag.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            if (recipeTags.Length > 100) { MessageBox.Show("Tags should not exceed 100 characters.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning); return; }


            string recipeIgrigients = RIngredients.Text.Trim();
            if (string.IsNullOrEmpty(recipeIgrigients)) { MessageBox.Show("Enter at least one Ingredirnt.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            if (recipeIgrigients.Length > 500) { MessageBox.Show("Igredients should not exceed 500 characters.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            if(!HasValidIngredient(recipeIgrigients)) { MessageBox.Show("There must be at least one ingredient in the ingredient line!", "Error", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            int _UserId = AppData.repo.GetUserIdByName(UserSession.Username).Data.Value;

            Recipe recipe = new Recipe
            {
                Name = recipeName,
                Description = recipeDescription,
                PhotoPath = recipeImage,
                UserId = _UserId,
                IngredientsStr = recipeIgrigients
            };
            var addRecipeResult = AppData.repo.AddRecipe(recipe);
            if (!addRecipeResult.IsSuccess || addRecipeResult.Data == null) { MessageBox.Show("Error adding the recipe.", "Error", MessageBoxButton.OK, MessageBoxImage.Error); return; }

            int recipeId = AppData.repo.GetRecipeIdByName(recipeName).Data.Value;

            var tagNames = recipeTags
                .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(t => t.Trim())
                .Where(t => t.Length > 0)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            foreach (var tagName in tagNames)
            {
                int tagId;
                var existingTagResult = AppData.repo.GetTagIdByName(tagName);

                if (existingTagResult.IsSuccess && existingTagResult.Data.HasValue) { tagId = existingTagResult.Data.Value; }
                else
                {
                    //новый тег
                    var newTag = new Tag { Name = tagName };
                    var addTagResult = AppData.repo.AddTag(newTag);

                    if (!addTagResult.IsSuccess) { MessageBox.Show($"Couldn't add tag: {tagName}", "Error", MessageBoxButton.OK, MessageBoxImage.Warning); continue; }

                    var getNewTagId = AppData.repo.GetTagIdByName(tagName);
                    if (!getNewTagId.IsSuccess || !getNewTagId.Data.HasValue) { MessageBox.Show($"Couldn't get the tag ID: {tagName}", "Error", MessageBoxButton.OK, MessageBoxImage.Warning); continue; }
                    
                    tagId = getNewTagId.Data.Value;
                }

                var linkResult = AppData.repo.AddTagToRecipe(recipeId, tagId);
                if (!linkResult.IsSuccess) { MessageBox.Show($"Couldn't link the '{tagName}' tag to the recipe.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning); }

            }


            foreach (var lstep in _steps)
            {
                Step step = new Step()
                { 
                    RecipeId = recipeId,
                    Description = lstep.Description,
                    PhotoPath = lstep.ImagePath
                };

                var linkResult = AppData.repo.AddStep(step);
                if (!linkResult.IsSuccess) { MessageBox.Show($"Couldn't add step: '{step.Description}'.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning); }
            }

            
            AppData.SaveChanges();

            if (UserSession.Role == "Admin")
                _frame.Navigate(new AdminMainPage5(_frame));
            else
                _frame.Navigate(new RecomendationPage1(_frame));
        }

        public void AddNextStep(object sender, RoutedEventArgs e)
        {
            _steps.Add(new StepItem { Id = _steps.Count + 1 ,  Description = "" });
        }

        private void AddImageEvent(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border border && border.DataContext is StepItem step)
            {
                var openFileDialog = new Microsoft.Win32.OpenFileDialog
                {
                    Filter = "Image files (*.png;*.jpeg;*.jpg)|*.png;*.jpeg;*.jpg"
                };

                if (openFileDialog.ShowDialog() == true)
                {
                    step.ImagePath = openFileDialog.FileName;
                }
            }
        }

        public bool HasValidIngredient(string ingredientsStr)
        {
            if (string.IsNullOrWhiteSpace(ingredientsStr))
                return false;

            var fullPattern = @"^(\s*\(\s*.+?\s*-\s*.+?\s*\)\s*)+$";

            return Regex.IsMatch(ingredientsStr, fullPattern);
        }

    }

    public class StepItem : INotifyPropertyChanged
    {
        private string _imagePath;
        public int Id { get; set; }
        public string Description { get; set; }

        public string ImagePath
        {
            get => _imagePath;
            set { _imagePath = value; OnPropertyChanged(nameof(ImagePath)); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public class NullToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => value == null ? Visibility.Collapsed : Visibility.Visible;

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

    public class InverseNullToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => value == null ? Visibility.Visible : Visibility.Collapsed;

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }


}
