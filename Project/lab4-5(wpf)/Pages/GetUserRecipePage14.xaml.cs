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
    /// Interaction logic for GetUserRecipePage14.xaml
    /// </summary>
    public partial class GetUserRecipePage14 : Page, INotifyPropertyChanged
    {
        private Frame _frame;
        private int _recId;

        private ObservableCollection<Comment> _comments = new ObservableCollection<Comment>();
        private ObservableCollection<StepItem> _steps;
        public ObservableCollection<StepItem> Steps
        {
            get => _steps;
            set { _steps = value; OnPropertyChanged(nameof(Steps)); }
        }

        public GetUserRecipePage14(Frame frame, int recId)
        {
            InitializeComponent();
            _frame = frame;
            _recId = recId;
            DataContext = this;

            Recipe recipe = AppData.repo.GetRecipeById(recId).Data;
            SetImage(recipe.PhotoPath);
            RName.Text = recipe.Name;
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

            LoadComments();
        }

        public string ConvertTagsToString(ICollection<Tag> tags)
        {
            if (tags == null || tags.Count == 0)
                return string.Empty;

            return string.Join(" ", tags.Select(tag => tag.Name).Where(name => !string.IsNullOrWhiteSpace(name)));
        }

        private void SetImage(string filePath)
        {
            try
            {
                BitmapImage bitmap = new BitmapImage(new Uri(filePath));
                PreviewImage.Source = bitmap;
                PreviewImage.Visibility = Visibility.Visible;
                DropText.Visibility = Visibility.Collapsed;
            }
            catch
            {
                MessageBox.Show("Invalid image file.");
            }
        }

        public void GoToBack(object sender, RoutedEventArgs e) => _frame.GoBack();

        public void DelUR(object sender, RoutedEventArgs e)
        {
                var result = MessageBox.Show($"Are you sure you want to delete this recipe?",
                                             "Confirmation of deletion",
                                             MessageBoxButton.YesNo,
                                             MessageBoxImage.Question);

                if (result != MessageBoxResult.Yes)
                {
                    // Пользователь передумал
                    return;
                }

                var res = AppData.repo.DelRecipe(_recId);
                if (!res.IsSuccess)
                {
                    MessageBox.Show(res.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                else
                {
                    AppData.SaveChanges();
                 _frame.Navigate(new RecomendationPage1(_frame));
                }
        }

        public void UpdUR(object sender, RoutedEventArgs e) => _frame.Navigate(new UpdRecipePage7(_frame, _recId));


        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        private void LoadComments()
        {
            var result = AppData.repo.GetAllComments(); // Замените на метод фильтрации по RecipeId, если он есть
            if (result.IsSuccess)
            {
                var recipeComments = result.Data
                    .Where(c => c.RecipeId == _recId)
                    .OrderByDescending(c => c.Date)
                    .ToList();

                _comments = new ObservableCollection<Comment>(recipeComments);
                CommentsList.ItemsSource = _comments;
            }
        }

        private void SubmitComment_Click(object sender, RoutedEventArgs e)
        {
            string message = CommentInput.Text.Trim();
            if (string.IsNullOrWhiteSpace(message))
            {
                MessageBox.Show("Comment cannot be empty.");
                return;
            }

            var comment = new Comment
            {
                Message = message,
                Date = DateTime.Now,
                RecipeId = _recId,
                UserId = AppData.repo.GetUserIdByName(UserSession.Username).Data.Value // если есть авторизация
            };

            var result = AppData.repo.AddComment(comment);

            if (result.IsSuccess)
            {
                _comments.Insert(0, comment); //добавить сверху
                CommentInput.Text = string.Empty;
            }
            else
            {
                MessageBox.Show("Failed to add comment.");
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
}
