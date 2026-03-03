using MyRecipies_DAL;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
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
    /// Interaction logic for UpdRecipePage7.xaml
    /// </summary>
    public partial class UpdRecipePage7 : Page
    {
        private Frame _frame;
        private int _recId;
        private string _recName;

        private ObservableCollection<StepItem> _steps;
        public ObservableCollection<StepItem> Steps
        {
            get => _steps;
            set { _steps = value; OnPropertyChanged(nameof(Steps)); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        public UpdRecipePage7(Frame frame, int recId)
        {
            InitializeComponent();
            _frame = frame;
            _recId = recId;
            this.DataContext = this;
            Recipe recipe = AppData.repo.GetRecipeById(recId).Data;
            SetImage(recipe.PhotoPath);
            RName.Text = recipe.Name;
            _recName = recipe.Name;
            RDescription.Text = recipe.Description;
            RTags.Text = ConvertTagsToString(recipe.Tags);
            RIngredients.Text = recipe.IngredientsStr;

            // Преобразование Step → StepItem
            var stepsData = AppData.repo.GetStepsByRecipeId(recId).Data;
            Steps = new ObservableCollection<StepItem>(
                stepsData.Select((s, index) => new StepItem
                {
                    Id = index + 1,
                    Description = s.Description,
                    ImagePath = s.PhotoPath
                })
            );
        }


        public string ConvertTagsToString(ICollection<Tag> tags)
        {
            if (tags == null || tags.Count == 0)
                return string.Empty;

            return string.Join(" ", tags.Select(tag => tag.Name).Where(name => !string.IsNullOrWhiteSpace(name)));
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

        public void GoToBack(object sender, RoutedEventArgs e) { _frame.GoBack(); }

        public void AddNextStep(object sender, RoutedEventArgs e)
        {
           // _steps.Add(new StepItem { Id = _steps.Count + 1, Description = "" });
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

        public void TryUpdateRecipe(object sender, RoutedEventArgs e)
        {
            if (PreviewImage.Source is not BitmapImage bitmapImage || bitmapImage.UriSource == null) { MessageBox.Show("Please add an image of the recipe.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            string recipeImage = bitmapImage.UriSource.LocalPath;
            string recipeName = RName.Text.Trim();
            string recipeDescription = RDescription.Text.Trim();
            string recipeTags = RTags.Text.Trim();
            string recipeIgrigients = RIngredients.Text.Trim();
            if (string.IsNullOrEmpty(recipeIgrigients)) { MessageBox.Show("Enter at least one Ingredirnt.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            if (recipeIgrigients.Length > 300) { MessageBox.Show("Igredients should not exceed 300 characters.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            if (!HasValidIngredient(recipeIgrigients)) { MessageBox.Show("There must be at least one ingredient in the ingredient line!", "Error", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            if (string.IsNullOrEmpty(recipeName)) { MessageBox.Show("Enter the name of the recipe.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            if (recipeName.Length > 100) { MessageBox.Show("The name of the recipe must not exceed 100 characters.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            if ( AppData.repo.GetRecipeIdByName(recipeName).IsSuccess && recipeName != _recName) { MessageBox.Show("The name of the recipe already exists in the database.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning); return; }


            if (string.IsNullOrEmpty(recipeDescription)) { MessageBox.Show("Enter a description of the recipe.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            if (recipeDescription.Length > 2000) { MessageBox.Show("The description must not exceed 2000 characters.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            if (string.IsNullOrEmpty(recipeTags)) { MessageBox.Show("Enter at least one tag.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            if (recipeTags.Length > 100) { MessageBox.Show("The tags must not exceed 100 characters.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            Recipe recipe = new Recipe
            {
                Name = recipeName,
                Description = recipeDescription,
                PhotoPath = recipeImage,
                IngredientsStr = recipeIgrigients
            };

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

                if (existingTagResult.IsSuccess && existingTagResult.Data.HasValue) { recipe.Tags.Add(AppData.repo.GetTagById(existingTagResult.Data.Value).Data); }
                else
                {
                    //новый тег
                    var newTag = new Tag { Name = tagName };
                    var addTagResult = AppData.repo.AddTag(newTag);

                    if (!addTagResult.IsSuccess) { MessageBox.Show($"Couldn't add tag: {tagName}", "Error", MessageBoxButton.OK, MessageBoxImage.Warning); continue; }

                    var getNewTagId = AppData.repo.GetTagIdByName(tagName);
                    if (!getNewTagId.IsSuccess || !getNewTagId.Data.HasValue) { MessageBox.Show($"Couldn't get the tag ID: {tagName}", "Error", MessageBoxButton.OK, MessageBoxImage.Warning); continue; }

                    recipe.Tags.Add(AppData.repo.GetTagById(getNewTagId.Data.Value).Data);
                }
            }

            var res = AppData.repo.UpdRecipe(_recId, recipe);

            foreach (var step in Steps)
            {
                if (string.IsNullOrWhiteSpace(step.Description))
                {
                    MessageBox.Show("Please fill in the description for all the steps.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (step.Description.Length > 2000)
                {
                    MessageBox.Show($"The description of the step should not exceed 2000 characters. Check the step {step.Id}.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            var oldSteps = AppData.repo.GetStepsByRecipeId(_recId).Data;
            if (oldSteps != null)
            {
                foreach (var step in oldSteps)
                {
                    var delResult = AppData.repo.DelStep(step.Id);
                    if (!delResult.IsSuccess)
                    {
                        MessageBox.Show($"Couldn't delete old step from ID {step.Id}", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }
            }
            foreach (var step in Steps)
            {
                var newStep = new Step
                {
                    Description = step.Description,
                    PhotoPath = step.ImagePath,
                    RecipeId = _recId
                };

                var addStepResult = AppData.repo.AddStep(newStep);
                if (!addStepResult.IsSuccess)
                {
                    MessageBox.Show($"Couldn't add a step {step.Id}", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            AppData.SaveChanges();

            if (UserSession.Role == "Admin")
                _frame.Navigate(new AdminMainPage5(_frame));
            else
                _frame.Navigate(new RecomendationPage1(_frame));
        }

        public bool HasValidIngredient(string ingredientsStr)
        {
            if (string.IsNullOrWhiteSpace(ingredientsStr))
                return false;

            var fullPattern = @"^(\s*\(\s*.+?\s*-\s*.+?\s*\)\s*)+$";

            return Regex.IsMatch(ingredientsStr, fullPattern);
        }

    }
}
